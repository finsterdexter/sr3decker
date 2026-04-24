# SR3Decker Code Review — Scope vs. Implementation

**Date:** 2026-04-24  
**Build Status:** Clean (0 warnings, 0 errors)  
**Test Status:** 378 green (126 DB + 252 Simulation)  
**Scope Document:** `CLAUDE.md`

---

## Executive Summary

The codebase is well-engineered, thoroughly tested, and feature-rich — but **large parts of it were built against an internal plan (`audit.md`) rather than the `CLAUDE.md` scope**. The result is a project that **passes all its own tests while violating several explicit requirements** from the scope document.

The most critical issue is that **the entire grid-connect flow bypasses the Matrix Operation resolution engine** — the central mechanic the scope defines. Additionally, **multiple core SR3 Matrix Operations are missing**, paydata simulation is incomplete, and **~30% of the codebase is dedicated to out-of-scope features** (Otaku, AI, Worms, Frames, cyberterminal construction, SOTA decay, cross-discipline interfaces, etc.).

---

## 🔴 Critical — Direct Scope Violations

### 1. Grid Traversal / Host Connection Bypasses Operation Resolution

**Scope requirement:**  
> "Connecting to a host is a sequence of Matrix Operations … Every hop is a Matrix Operation resolved with visible dice."

**What the code does:**  
`ConnectTabViewModel` has three buttons — **Jack In**, **Traverse**, **Log On** — that mutate session state directly without rolling dice or invoking resolvers:

| Button | Method Called | Dice Rolled? | Operation Resolver Used? |
|--------|--------------|--------------|--------------------------|
| Jack In | `MatrixSessionService.StartSession()` | ❌ No | ❌ No |
| Traverse | `MatrixSessionService.TraverseGrid()` | ❌ No | ❌ No |
| Log On | `MatrixSessionService.LogOntoHost()` | ❌ No | ❌ No |

`StartSession` adds a `JackpointSegment` + `GridSegment` directly. `TraverseGrid` adds another `GridSegment`. `LogOntoHost` adds a `HostSegment`. None of them go through `OperationRegistry.Resolve()`.

**Impact:** The scope's central loop — "Logon to LTG → Logon to RTG → … → Locate Host → Logon to Host, every hop resolved with visible dice" — is **not implemented in the UI at all**. The `LogonToLtgResolver`, `LogonToHostResolver`, and `LocateHostResolver` classes exist, but the Connect tab never calls them.

**Evidence:**
- `ConnectTabViewModel.cs:84-113` (`JackIn` command)
- `ConnectTabViewModel.cs:115-135` (`Traverse` command)
- `ConnectTabViewModel.cs:137-154` (`LogOn` command)
- `MatrixSessionService.cs:47-55` (`StartSession`)
- `MatrixSessionService.cs:97-111` (`TraverseGrid`)
- `MatrixSessionService.cs:113-119` (`LogOntoHost`)

**Note:** `CanonicalWalkthroughTests` reproduces this same bypass pattern — it calls `StartSession` + `LogOntoHost` directly, then tests operations. The tests validate the wrong connect flow.

---

### 2. Missing Core SR3 Matrix Operations

**Scope requirement:**  
> "All Matrix Operations from the SR3 rules must be available to the user, not a curated subset."

The implementation has **48 operations** (enum values + resolvers). The SR3 core rulebook (p.214–221) defines additional system operations that are **completely absent**:

| Missing Operation | SR3 Source | Impact |
|-------------------|-----------|--------|
| `Decrypt Access` | Core p.214 | Needed to defeat Scramble IC on SANs before logon |
| `Decrypt File` | Core p.214 | Needed to read encrypted files / paydata |
| `Decrypt Slave` | Core p.214 | Needed to control encrypted slave devices |
| `Control Slave` | Core p.214 | Different from `Monitor Slave`; needed to actually operate slaved devices |
| `Edit Slave` | Core p.214 | Modify data sent to/from slave devices |
| `Locate Access Node` | Core p.214 | Find SANs / access points on a grid |
| `Locate IC` | Core p.216 | Find IC programs in a node |
| `Locate Slave` | Core p.216 | Find slaved devices |
| `Logon to RTG` | Core p.218 | Required hop when leaving local LTG |
| `Make Comcall` | Core p.218 | Place Matrix phone calls |
| `Tap Comcall` | Core p.218 | Eavesdrop on Matrix calls |

**Evidence:**
- `SystemOperationKind.cs` — 48 values, none of the above
- `Operations/Resolvers/` — 48 resolver files, none of the above
- `Schema/002_sr3decker_seed.sql` — 48 seeded rows

**Note:** `Browse` is a utility (reduces TN for Locate ops), not a system operation — but since no `Locate Access Node` / `Locate Slave` operations exist, `Browse` has nothing to support.

---

### 3. Paydata Simulation Is Incomplete

**Scope requirement:**  
> "Paydata is simulated per SR3 rules (browse/download/decrypt, value tables, pay-off)."

**What's missing:**

| Requirement | Status | Evidence |
|-------------|--------|----------|
| `Browse` to find paydata | ⚠️ Partial | `Browse` utility is referenced in tests but no `Browse` system operation exists; `LocatePaydata` exists but is a supplement op, not the core browse mechanic |
| `Download` paydata | ✅ | `DownloadFile` resolver exists |
| `Decrypt` paydata | ❌ Missing | No `Decrypt File` / `Decrypt Access` operations; `PaydataFile.EncryptionRating` is stored but never used |
| Value tables (size/color → nuyen) | ❌ Missing | `PaydataFile.StreetValueNuyen` is hardcoded; no generation per SR3 Matrix supplement p.49–50 tables |
| Pay-off (selling to fences) | ❌ Missing | No simulation of finding a fence or receiving payment |

**Evidence:**
- `PaydataFile.cs` — stores `EncryptionRating` and `StreetValueNuyen` but no mechanics use them
- `LocatePaydataResolver.cs` — reveals paydata on success, but doesn't generate it
- No `Decrypt*` resolvers exist

---

### 4. No Security Sheaf Generation Per SR3 Rules

**Scope requirement:**  
> "When the decker connects to a host, that host has a Security Sheaf — either generated per SR3 rules or supplied by a GM user."

**What's implemented:**
- 4 hardcoded host templates with hand-written sheaf steps (18 steps total)
- GM can manually edit sheaves or import from templates

**What's missing:**
- **No procedural sheaf generator** based on host Security Rating / Color
- SR3 core p.210 and Matrix supplement have algorithms for generating step triggers, IC types, and ratings based on host color
- The scope says "generated per SR3 rules **or** supplied by a GM" — the first option is absent

**Evidence:**
- `Schema/002_sr3decker_seed.sql:60-94` — only 4 host templates, hand-written sheaves
- `SecuritySheafRunner.cs` — evaluates existing sheaves, never generates them
- `SecuritySheafTabViewModel.cs` — GM tools for editing/importing, no "Generate" button

---

### 5. Static In-Code Catalogs Exist Despite Explicit Prohibition

**Scope requirement:**  
> "No static in-code catalogs. All rule data lives in SQLite."

**What's in the code:**

| Static Catalog | Location | Type |
|----------------|----------|------|
| `SystemOperationKind` enum | `Data/Operations/SystemOperationKind.cs` | 48 hardcoded values |
| `IcType` enum | `Data/Ic/IcType.cs` | 19 hardcoded values |
| `SheafAction` enum | `Data/Hosts/SheafAction.cs` | 7 hardcoded values |
| `ScenarioCatalog` | `Avalonia/Services/Scenarios/ScenarioCatalog.cs` | Hardcoded scenario definitions |
| `ProgramType` enum | `Data/Programs/ProgramType.cs` | 9 hardcoded values |
| `GridScope` / `GridConnectionType` / `JackpointType` | `Data/Grids/*.cs` | Hardcoded enums |

**Note:** While some enums are unavoidable in a typed language, the scope explicitly says **"No static in-code catalogs. All rule data lives in SQLite."** The sidecar DB seed SQL (`Schema/002_sr3decker_seed.sql`) is itself a static text file — it is not truly data-driven. Adding a new operation requires editing **three** static artifacts (C# enum, C# resolver class, SQL seed) rather than just adding a DB row.

---

## 🟠 Major — Functional Deficiencies

### 6. Detection Factor Calculation Is Incomplete

**Current code** (`Simulation/Tests/DetectionFactor.cs`):
```csharp
var sleazeRating = ...Max();  // only Sleaze
df = (PersonaMasking + sleazeRating) / 2;
var cloak = ...FirstOrDefault();  // only Cloak
if (cloak is not null) df += cloak.Rating / 2;
```

**Issues:**
- `Camo` and `Decoy` are listed as "masking utilities" in `MatrixShellViewModel.cs:126` but are **not** counted in DF
- The scope of DF bonuses from Matrix supplement utilities is unclear, but the code is inconsistent with its own UI

**Evidence:**
- `Simulation/Tests/DetectionFactor.cs`
- `Avalonia/ViewModels/MatrixShellViewModel.cs:125-137`

---

### 7. Cybercombat Damage Model Is Oversimplified

**Issues:**

| SR3 Rule | Implementation | Gap |
|----------|---------------|-----|
| IC damage uses damage codes (L/M/S/D) | `ConditionMonitor` tracks raw boxes | `IcBehaviorBase` / `CybercombatController` use raw box counts |
| IC crashes when damage reaches its Condition Monitor (rating-based) | Hardcoded crash at `>= 10` boxes | `CybercombatController.cs:110` |
| Decker wound modifiers apply to Matrix Tests | No modifier application | `OperationResolverBase` never checks `PersonaStun` or `DeckPhysical` |
| Blaster IC damage code is (Host Rating)M or higher | `BlasterIcBehavior` deals `roll.Successes` raw boxes | Should use damage-code-to-boxes conversion |

**Evidence:**
- `CybercombatController.cs:106-111`
- `BlasterIcBehavior.cs`
- `OperationResolverBase.cs` — no wound modifier lookup

---

### 8. Analyze Host Reveals Information Incorrectly

**SR3 core p.215:**  
Analyze Host success thresholds determine what's revealed:
- 1 success = host color
- 3 successes = Security Rating
- 5 successes = security code
- 7+ successes = all info

**Current code** (`AnalyzeHostResolver.cs`):
```csharp
if (result.Succeeded && context.Host is { } host)
    context.Session.KnowledgeFor(host.Id).HostRatingKnown = true;
```

Any success reveals everything (because `HostRatingKnown` flips a single bool). The per-success-threshold granularity is missing.

**Same issue** for `AnalyzeSubsystem` — it reveals the subsystem on any success, but SR3 implies some subsystems might need more successes.

**Evidence:**
- `Operations/Resolvers/AnalyzeHostResolver.cs`
- `Operations/Resolvers/AnalyzeSubsystemResolver.cs`

---

### 9. Program Loading Ignores Memory Constraints

**SR3 core p.206:** Cyberdecks have **Active Memory** and **Storage Memory**. Loading programs requires fitting them into Active Memory.

**Current code:**
- `DeckerTabViewModel.cs` — `LoadedPrograms` is an `ObservableCollection<Program>` with no size validation
- `SwapMemory` operation exists (`SwapMemoryResolver`) but does not check or enforce memory limits
- The `Cyberdeck` model has `ActiveMemory` and `StorageMemory` fields, but they are **never read**

**Evidence:**
- `Avalonia/ViewModels/Tabs/DeckerTabViewModel.cs:98-107`
- `Data/Deck/Cyberdeck.cs` — ActiveMemory/StorageMemory never consumed

---

### 10. Ongoing Operations Lack Enforcement

Several operations (`Monitor Slave`, `Trace MXP Address`, `Triangulate`, `Intercept Data`, `Decoy`) are classified as **Ongoing** in the sidecar DB. The code adds their names to `ActiveOngoingOperations` (a string list), but:
- No mechanic enforces that only one Ongoing operation can run at a time
- No mechanic consumes decker actions to maintain them
- No mechanic applies their ongoing effects (e.g., `Monitor Slave` doesn't actually let you see slave camera feeds)
- The list is never cleaned up when the decker logs off or changes hosts

**Evidence:**
- `MatrixSession.cs:23` — `ActiveOngoingOperations` is a `List<string>`
- `Operations/Resolvers/MonitorSlaveResolver.cs` — adds to list, no further effect
- `Operations/Resolvers/TraceMxpAddressResolver.cs` — same pattern

---

## 🟡 Moderate — Design / Bloat Issues

### 11. Massive Out-of-Scope Feature Bloat

The scope is explicitly a **"Shadowrun 3rd Edition Matrix simulator" for a decker**. The following subsystems are **not mentioned in the scope** but have significant code, tests, and DI registration:

| Feature | Files | Tests | Notes |
|---------|-------|-------|-------|
| **Cyberterminal construction** | `Data/Deck/CyberterminalBlueprint.cs`, `Simulation/Construction/CyberterminalBuilder.cs` | `CyberterminalBuilderTests` (7) | Building custom decks from parts |
| **Otaku** | `Data/Otaku/Otaku.cs`, `Data/Otaku/Channel.cs` | None | Data model only, no sim layer |
| **Matrix AI** | `Data/Ai/MatrixAi.cs` | None | Data model only |
| **Frames / Agents** | `Data/Frames/*.cs`, `Simulation/Frames/*.cs` | `FrameAndWormRuntimeTests` (6) | Frame runtime controller |
| **Worms** | `Data/Worms/*.cs`, `Simulation/Worms/*.cs` | `FrameAndWormRuntimeTests` (6) | Worm infection + runner |
| **SOTA decay** | `Simulation/Sota/SotaDecay.cs` | `SotaDecayTests` (7) | Gear degradation over time |
| **UV hosts** | `Simulation/UvHosts/UvHostEffects.cs` | `UvHostEffectsTests` (6) | Ultraviolet host rules |
| **Archaic systems** | `Simulation/Archaic/ArchaicSystemEffects.cs` | `CrossDisciplineTests` (2) | Pre-Crash host rules |
| **Rigger-Matrix** | `Simulation/CrossDiscipline/RiggerMatrixInterface.cs` | `CrossDisciplineTests` (4) | VCR interaction |
| **Awakened-Matrix** | `Simulation/CrossDiscipline/AwakenedMatrixInterface.cs` | `CrossDisciplineTests` (4) | Magic interaction |
| **Rulebook hyperlinks** | `Avalonia/Services/Rulebook/*.cs` | `RulebookLinkServiceTests` (4) | PDF launcher |
| **Scenario catalog** | `Avalonia/Services/Scenarios/*.cs` | `ScenarioCatalogTests` (4) | Hardcoded quick-start scenarios |

**Impact:** These features are well-tested and may be useful, but they represent **~30% of the codebase** and create maintenance burden. More importantly, they suggest development effort was diverted from core scope gaps (missing operations, sheaf generation, proper connect flow) toward nice-to-have supplement content.

---

### 12. Grid System Is a Free-Text Fabricator, Not a Database

**Scope expectation:**  
The decker traverses actual LTG/RTG/PLTG grids (Seattle LTG → UCAS RTG → etc.).

**Current implementation:**  
`ConnectTabViewModel` has text boxes for grid name, scope, color, and rating. The user types whatever they want and clicks **Traverse**. There is **no grid database**. No canonical Seattle LTG, no UCAS RTG, no Japan RTG.

**Evidence:**
- `ConnectTabViewModel.cs:76-79` — `TraverseGridName`, `TraverseGridScope`, etc. are string/int properties bound to text boxes
- No `GridRepository` or `ReadGridsQuery` exists in the Database project
- `ScenarioCatalog` hardcodes `"Seattle LTG"` and `"Restricted LTG"` as strings

---

### 13. Host Templates Are Too Limited

Only **4 host templates** exist (Blue-3, Green-5, Orange-8, Red-11). SR3 implies a much broader range of hosts. No procedural generation exists for:
- Subsystem ratings (they're all equal to security rating in templates)
- Paydata files
- Sheaf steps

**Evidence:**
- `Schema/002_sr3decker_seed.sql:60-67`

---

### 14. `JackOut` and `GracefulLogoff` Resolvers Exist But UI Bypasses Them

The `JackOutResolver` and `GracefulLogoffResolver` are fully implemented (with dump-shock logic, tally checks, etc.), but the Connect tab's **Log Off** button calls `MatrixSessionService.LogOff()` directly instead of executing the operation through the resolver.

This means:
- Dump shock from `JackOut` is never triggered via the UI
- `GracefulLogoff` conditions (can't log off while IC active) are never checked via the UI
- The Log tab will show "Logged off." but won't show the operation roll

**Evidence:**
- `ConnectTabViewModel.cs:203-215` — `LogOff` command calls `_session.LogOff()`
- `Operations/Resolvers/JackOutResolver.cs` — full dump-shock implementation, never called by UI
- `Operations/Resolvers/GracefulLogoffResolver.cs` — IC check implementation, never called by UI

---

### 15. `OperationContext.TargetSubsystem` Is Often Wrong in Tests

`PerOperationEndToEndTests` builds fake `SystemOperationSpec` objects with `DefaultTargetSubsystem()` helper. This helper duplicates logic that should live in the sidecar DB, and it drifts from the seeded data. For example, if a developer changes the seed SQL to make `CrashHost` target `Access` instead of `Control`, the tests would still pass their fake spec but the real app would behave differently.

**Evidence:**
- `PerOperationEndToEndTests.cs:438-460` — `DefaultTargetSubsystem()` hardcodes subsystem mappings

---

## Summary Table

| # | Issue | Severity | Scope Clause |
|---|-------|----------|-------------|
| 1 | Connect flow bypasses operation resolution | 🔴 Critical | "Every hop is a Matrix Operation resolved with visible dice" |
| 2 | Missing core SR3 operations (Decrypt*, Control Slave, Edit Slave, Locate IC/Slave/Access Node, Logon to RTG, Make/Tap Comcall) | 🔴 Critical | "All Matrix Operations from the SR3 rules must be available" |
| 3 | Paydata simulation incomplete (no decrypt, no value tables, no pay-off) | 🔴 Critical | "Paydata is simulated per SR3 rules (browse/download/decrypt, value tables, pay-off)" |
| 4 | No security sheaf generation per SR3 rules | 🔴 Critical | "host has a Security Sheaf — either generated per SR3 rules or supplied by a GM user" |
| 5 | Static in-code catalogs exist | 🔴 Critical | "No static in-code catalogs. All rule data lives in SQLite." |
| 6 | Detection Factor calculation incomplete | 🟠 Major | Core mechanic |
| 7 | Cybercombat damage model oversimplified | 🟠 Major | Core mechanic |
| 8 | Analyze Host reveals info incorrectly | 🟠 Major | Core mechanic |
| 9 | Program loading ignores memory constraints | 🟠 Major | Core mechanic |
| 10 | Ongoing operations lack enforcement | 🟠 Major | Core mechanic |
| 11 | Out-of-scope feature bloat (~30% of codebase) | 🟡 Moderate | Scope discipline |
| 12 | Grid system is free-text, not a database | 🟡 Moderate | "traverse the grid hierarchy" |
| 13 | Only 4 host templates, no procedural generation | 🟡 Moderate | Host diversity |
| 14 | JackOut/GracefulLogoff resolvers exist but UI bypasses them | 🟡 Moderate | UI/Resolver consistency |
| 15 | Tests duplicate seed logic, creating drift risk | 🟡 Moderate | Test maintainability |

---

## Recommended Priority Order for Fixes

1. **Fix the connect flow** — make `Jack In`, `Traverse`, and `Log On` execute their corresponding operation resolvers (`LogonToLtg`, `LogonToHost`, grid traversal ops) through the dice dialog.
2. **Add missing core operations** — at minimum: `Decrypt Access`, `Decrypt File`, `Decrypt Slave`, `Control Slave`, `Edit Slave`, `Locate IC`, `Locate Slave`, `Locate Access Node`, `Logon to RTG`.
3. **Complete paydata simulation** — add decrypt mechanics, procedural value generation, and pay-off flow.
4. **Implement sheaf generation** — build a generator that produces sheaves per SR3 rules from host rating + color.
5. **Remove or isolate out-of-scope features** — move Otaku, AI, cyberterminal construction, SOTA decay, etc. to a separate branch or `#ifdef` them out.
6. **Fix Analyze Host / Analyze Subsystem** — implement per-success-threshold revelation.
7. **Enforce program memory limits** — validate `ActiveMemory` when loading programs.
8. **Build a grid database** — replace free-text grid entry with actual LTG/RTG/PLTG records.

---

*This review was generated by comparing `CLAUDE.md` line-by-line against the actual source code, database schema, tests, and UI views.*
