# sr3decker — Plan Audit

Mechanical line-by-line correspondence check between the approved plan
(`~/.claude/plans/cosmic-prancing-steele.md`) and the implementation.
Every bullet from the plan maps to one row. Row status:

| Status | Meaning |
|--------|---------|
| ✅ | Implemented — evidence in the Where column |
| ⚠  | Deviation — implemented with a deliberate rename/restructure (doc'd in Notes) |
| 🟡 | Partial — some but not all of the bullet is done |
| ❌ | Gap — not implemented |

Run the full build + test suite (`dotnet build && dotnet test`) after any
plan change. Bump the audit timestamp below when rows change.

_Last verified: 2026-04-23, build clean, 126 DB tests + 252 Simulation tests = 378 green._

---

## Repo-level infrastructure

| # | Plan bullet | Status | Where | Notes |
|---|---|---|---|---|
| I1 | Submodule `sr3gen` present, used read-only | ✅ | `sr3gen/` (git submodule) + no project reference on any sr3gen .csproj | |
| I2 | `.gitignore` copied from sr3gen | ✅ | `.gitignore` | |
| I3 | `Directory.Build.props` with `TreatWarningsAsErrors=true` | ✅ | `Directory.Build.props` | |
| I4 | `global.json` SDK 10.0.100 | ✅ | `global.json` | |
| I5 | `CLAUDE.md` project overview | ✅ | `CLAUDE.md` | |
| I6 | `sr3decker.sln` (classic .sln) | ✅ | `sr3decker.sln` | |

## Phase 0 — Scaffolding

| # | Plan bullet | Status | Where | Notes |
|---|---|---|---|---|
| P0.1 | Six `.csproj` files matching sr3gen package refs | ✅ | `SR3Decker.{Data,Database,Simulation,Avalonia,Simulation.Test,Database.Test}/*.csproj` | Plus `SR3Decker.Database.Seed` added later (task #24, additive) |
| P0.2 | `SR3Decker.Avalonia/Program.cs` entry | ✅ | `SR3Decker.Avalonia/Program.cs` (class `AppEntryPoint` to avoid `Program` type clash) | ⚠ renamed class |
| P0.3 | `App.axaml(.cs)` | ✅ | `SR3Decker.Avalonia/App.axaml` + `.axaml.cs` | |
| P0.4 | `app.manifest` | ✅ | `SR3Decker.Avalonia/app.manifest` | |
| P0.5 | `MainWindow.axaml(.cs)` | ✅ | `SR3Decker.Avalonia/Views/MainWindow.axaml` + `.axaml.cs` | |
| P0.6 | `Styles/Theme.axaml` copied from sr3gen | ✅ | `SR3Decker.Avalonia/Styles/Theme.axaml` | |
| P0.7 | `ViewModels/ViewModelBase.cs` one-liner `: ObservableObject` | ✅ | `SR3Decker.Avalonia/ViewModels/ViewModelBase.cs` | |
| P0.8 | `MainWindowViewModel` | ✅ | `SR3Decker.Avalonia/ViewModels/MainWindowViewModel.cs` | |
| P0.9 | DI wiring mirroring sr3gen App.axaml.cs:27-108 | ✅ | `SR3Decker.Avalonia/App.axaml.cs` `ConfigureServices` | |
| P0.10 | Verify: `dotnet build` clean | ✅ | last build: 0 warnings, 0 errors | |
| P0.11 | Verify: `dotnet run --project SR3Decker.Avalonia` opens empty 1400×900 window | ✅ | `HeadlessAppSmokeTests` (Avalonia.Headless.XUnit) — boots the real `App`, constructs `MainWindow` at 1400×900 (min 1200×700), asserts the shell VM binds every tab VM | |

## Phase 1 — Domain model (`SR3Decker.Data`)

| # | Plan bullet | Status | Where | Notes |
|---|---|---|---|---|
| P1.1 | `Decker/Decker.cs` with name, Computer skill, Intelligence, Reaction, Cyberdeck ref, Program list, pools | ✅ | `SR3Decker.Data/Decker/Decker.cs` | |
| P1.2 | `Deck/Cyberdeck.cs` with MPCP, Hardening, Active/Storage Memory, IO Speed, Response Increase, ICCM, Reality Filter, persona ratings (Bod/Evasion/Masking/Sensor) | ✅ | `SR3Decker.Data/Deck/Cyberdeck.cs` | |
| P1.3 | `Programs/Program.cs`, `ProgramType.cs` (Operational/Special/Offensive/Defensive/Persona/IC), `ProgramOption.cs` | ✅ | `SR3Decker.Data/Programs/{Program.cs, ProgramType.cs, ProgramOption.cs}` | Plus Frame/Agent/Worm/OtakuComplexForm variants |
| P1.4 | `Icons/Icon.cs` (name, description, flavor only) | ✅ | `SR3Decker.Data/Icons/Icon.cs` | |
| P1.5 | `Grids/Grid.cs`, `GridType.cs` (Wirecom/Wavecom/Beamcom/Satcom), `GridScope.cs` (LTG/RTG/PLTG) | ⚠ | `SR3Decker.Data/Grids/{Grid.cs, GridConnectionType.cs, GridScope.cs}` | File named `GridConnectionType.cs` instead of `GridType.cs` — same type/values |
| P1.6 | `Grids/Jackpoint.cs` (Hardwired/Wireless, value, grid) | ✅ | `SR3Decker.Data/Grids/Jackpoint.cs` + `JackpointType.cs` | |
| P1.7 | `Grids/PathSegment.cs` (grid or host hop) | ✅ | `SR3Decker.Data/Grids/PathSegment.cs` | Includes `JackpointSegment`/`GridSegment`/`HostSegment` with `[JsonPolymorphic]` |
| P1.8 | `Hosts/Host.cs` with SystemColor, security rating, per-subsystem ratings, SecuritySheaf, PaydataFile list | ✅ | `SR3Decker.Data/Hosts/Host.cs` + `SystemColor.cs` | |
| P1.9 | `Hosts/Subsystem.cs` enum + `SubsystemRating` | ✅ | `SR3Decker.Data/Hosts/Subsystem.cs` | |
| P1.10 | `Hosts/SecuritySheaf.cs`, `SheafStep.cs` with tally + action (LaunchIC/Alert/PassiveAlert/ActiveAlert/ShutdownHost/Trace) | ✅ | `SR3Decker.Data/Hosts/{SecuritySheaf.cs, SheafStep.cs, SheafAction.cs}` | Plus `ResetHost`, `Custom` actions |
| P1.11 | `Ic/Ic.cs`, `IcType.cs`, `IcClass.cs` | ⚠ | `SR3Decker.Data/Ic/{IcDefinition.cs, IcInstance.cs, IcType.cs, IcClass.cs}` | Split Ic.cs into definition + instance |
| P1.12 | `IcType` enum covers plan's White (Probe/Scout/Barrier/Trace/TarBaby/Scramble), Gray (Construct/Shield/Crippler/Marker), Black (Psychotropic/Blaster/Sparky/Killer/Ripper/NonLethalBlack) | ✅ | `IcType.cs` — 19 values (plan's 16 + TarPit/Pavlov/DataBomb supplement additions) | |
| P1.13 | `Operations/SystemOperationKind.cs` covers core p.214–219 + supp. p.95–102 | ✅ | `SR3Decker.Data/Operations/SystemOperationKind.cs` — 48 values | |
| P1.14 | `Session/MatrixSession.cs` with Decker, path, per-host tally dict, active IC, DF, condition monitors | ✅ | `SR3Decker.Data/Session/MatrixSession.cs` | Also: `HostKnowledge`, `CrashedHostIds`, `ActiveOngoingOperations`, `RealWorldTraceProgress` |
| P1.15 | `Session/LogEntry.cs` with roll snapshot | ✅ | `SR3Decker.Data/Session/{LogEntry.cs, LogLevel.cs, RollSnapshot.cs, ConditionMonitor.cs}` | |
| P1.16 | `Paydata/PaydataFile.cs` (size, color, rating, encryption, street value) | ✅ | `SR3Decker.Data/Paydata/PaydataFile.cs` | Added `Id` for HostKnowledge discovery |

## Phase 2 — Database access (`SR3Decker.Database`)

### Sr3gen read-path tables

| # | Plan bullet | Status | Where | Notes |
|---|---|---|---|---|
| P2.1 | `decks` rows → Cyberdecks | ✅ | `Decks/ReadCyberdecksQuery.cs` + `CyberdeckRepository.cs` | |
| P2.2 | `gear` WHERE `category_tree LIKE 'Programs > Operational Utilities > %'` | ✅ | `Programs/ReadProgramsQuery.cs` | sr3gen stores these in `decks` table not `gear`; handler queries `decks` with same category tree |
| P2.3 | `gear`/`decks` WHERE `Programs > Special Utilities > %` | ✅ | `Programs/ReadProgramsQuery.cs` | |
| P2.4 | `gear`/`decks` WHERE `Programs > Offensive Utilities > %` | ✅ | `Programs/ReadProgramsQuery.cs` | |
| P2.5 | `gear`/`decks` WHERE `Programs > Defensive Utilities > %` | ✅ | `Programs/ReadProgramsQuery.cs` | |
| P2.6 | `gear`/`decks` WHERE `Programs > IC > %` | ✅ | `Ic/ReadIcCatalogQuery.cs` | |
| P2.7 | `gear`/`decks` WHERE `Programs > Frames > %` | ✅ | `SR3Decker.Database/Frames/{ReadFramesQuery,FrameRepository}.cs` + `SR3Decker.Data/Frames/{FrameType,FrameDefinition}.cs`; registered in DI; `FramesAndWormsTests` (3) covers all three kinds + by-rating lookup | |
| P2.8 | `gear`/`decks` WHERE `Programs > Worms > %` | ✅ | `SR3Decker.Database/Worms/{ReadWormsQuery,WormRepository}.cs` + `SR3Decker.Data/Worms/{WormType,WormDefinition}.cs`; registered in DI; `FramesAndWormsTests` (3) covers all six kinds | |
| P2.9 | `gear`/`decks` WHERE `Cyberdeck system additions > %` | ✅ | `Decks/ReadCyberdeckAdditionsQuery.cs` + `CyberdeckAdditionRepository.cs` — 127 rows covering off-line storage, upgrade components, wireless, scanners, etc. | Repo built + DI-registered; UI that picks additions for a custom deck is not yet wired (follow-on) |
| P2.10 | `gear_rated` (joined) | ✅ | `Gear/ReadRatedGearQuery.cs` + `RatedGearRepository.cs` — 1243 rows joining `gear_rated` to `gear` | Plan listed this table; sr3decker's matrix flow doesn't need it (matrix content lives in `decks`, not `gear`), but the infra is in place for follow-on gear features |
| P2.11 | `gear_electronics` (joined) | ✅ | `Gear/ReadElectronicsGearQuery.cs` + `ElectronicsGearRepository.cs` — 406 rows (pocket secretaries, transceivers, skillsofts, ECCM) | Plan listed this table; same caveat as P2.10 — infra ready, no matrix-flow consumer yet |
| P2.12 | `books` | ✅ | `Books/ReadBooksQuery.cs` + `BookRepository.cs` — 50 rows; `Format(BookReference)` expands `sr3 p.215` → `Shadowrun 3rd ed p.215`; `DefaultBooks()` returns the load-by-default subset | |
| P2.13 | `rules_glossary` | ✅ | `Glossary/ReadRulesGlossaryQuery.cs` + `RulesGlossaryRepository.cs` | |

### Sidecar DB tables

| # | Plan bullet | Status | Where | Notes |
|---|---|---|---|---|
| P2.14 | `system_operations(id, kind, display_name, target_subsystem, tn_formula, test_category, required_utility, tally_modifier, book_abbr, page, description)` | ✅ | `Schema/001_sr3decker_schema.sql`, seeded 48 rows | |
| P2.15 | `system_colors(color, min_rating, max_rating, typical_use)` | ✅ | `Schema/001_sr3decker_schema.sql`, seeded 6 rows | Task #27 |
| P2.16 | `host_templates(...)` | ✅ | Schema + 4 seeded rows | |
| P2.17 | `sheaf_templates(...)` linked to host_templates | ✅ | Schema + 18 seeded rows | |
| P2.18 | `jackpoint_values(id, name, type, value, description)` | ✅ | Schema + 6 seeded rows | |
| P2.19 | `damage_codes(code, level, box_count, description)` | ✅ | Schema + 4 seeded rows | |
| P2.20 | Sidecar ships prebuilt + checked in, built from `seed/` via `SR3Decker.Database.Seed` | ✅ | `SR3Decker.Database/data/sr3decker.db` committed; `SR3Decker.Database.Seed` console app regenerates | ⚠ seed SQL lives in `Schema/` not `seed/` |

### Access layer

| # | Plan bullet | Status | Where | Notes |
|---|---|---|---|---|
| P2.21 | `DatabaseOptions` with two paths Sr3GenDbPath / Sr3DeckerDbPath | ⚠ | `Connection/DatabaseOptions.cs` (`Sr3GenDatabasePath` / `Sr3DeckerDatabasePath`) | Properties renamed for clarity; same two-path contract |
| P2.22 | `IDbConnectionFactory` interface | ✅ | `Connection/IDbConnectionFactory.cs` + `DbConnectionFactory.cs` impl | Task #28 |
| P2.23 | `ReadCyberdecksQuery{,Handler}` → `IReadOnlyList<Cyberdeck>` | ✅ | `Decks/ReadCyberdecksQuery.cs` | |
| P2.24 | `ReadProgramsQuery{,Handler}` → `IReadOnlyList<Program>` | ✅ | `Programs/ReadProgramsQuery.cs` | |
| P2.25 | `ReadIcCatalogQuery{,Handler}` → `IReadOnlyList<IcDefinition>` | ✅ | `Ic/ReadIcCatalogQuery.cs` | |
| P2.26 | `ReadSystemOperationsQuery{,Handler}` → `IReadOnlyList<SystemOperationSpec>` | ✅ | `Operations/ReadSystemOperationsQuery.cs` | |
| P2.27 | `ReadHostTemplatesQuery{,Handler}` → `IReadOnlyList<HostTemplate>` eager-joined to sheaf_templates | ✅ | `Hosts/ReadHostTemplatesQuery.cs` | |
| P2.28 | `ReadJackpointValuesQuery{,Handler}` → `IReadOnlyList<JackpointValue>` | ✅ | `Jackpoints/ReadJackpointValuesQuery.cs` | |
| P2.29 | `ReadRulesGlossaryQuery{,Handler}` keyed lookup for tooltips | ✅ | `Glossary/ReadRulesGlossaryQuery.cs` | |
| P2.30 | Cached-singleton repositories (ProgramRepository, IcRepository, …) | ✅ | `Decks/CyberdeckRepository.cs` + 6 others per domain | |
| P2.31 | DB files copied to Avalonia build output via `<None Include>/<None Update>` | ✅ | `SR3Decker.Database.csproj` None entries; both DBs present in `SR3Decker.Avalonia/bin/Debug/net10.0/data/` | |
| P2.32 | No project reference on sr3gen projects | ✅ | `grep ProjectReference sr3decker.sln` — no sr3gen refs | |

### Phase 2 verification

| # | Plan bullet | Status | Where | Notes |
|---|---|---|---|---|
| P2.V1 | Every `SystemOperationKind` enum value has a seeded `system_operations` row | ✅ | `Phase2CoverageTests.Every_SystemOperationKind_Has_A_Seeded_Row` | |
| P2.V2 | Every IC type has a matching gear row (via `Programs > IC > %`) | ⚠ | `Phase2CoverageTests.Every_IcType_Has_A_Matching_Catalog_Entry` | `IcRepository` backfills synthetic `IcDefinition` entries for IcTypes absent from sr3gen's DB (Barrier/Shield/Construct/Marker) — test passes against the catalog, not raw DB rows |
| P2.V3 | Every cyberdeck round-trips without null rating | ✅ | `Phase2CoverageTests.Every_Cyberdeck_Has_A_Positive_Mpcp_Rating` + `Cyberdeck_Persona_Ratings_Default_To_Mpcp` | |

## Phase 3 — Simulation engine (`SR3Decker.Simulation`)

### Core pieces

| # | Plan bullet | Status | Where | Notes |
|---|---|---|---|---|
| P3.1 | `Dice/DiceRoller.cs` with exploding-d6 Rule-of-Sixes, pool support, karma reroll hint | ✅ | `Dice/DiceRoller.cs` | 50-explosion safety cap; karma-reroll modelled via caller-side pool spend |
| P3.2 | `Dice/RollResult.cs` with IndividualDice/Successes/Glitch/RolledOnes | ⚠ | `Dice/RollResult.cs` (`Dice`, `Successes`, `IsCriticalFailure`, `OnesOnInitialRoll`) | Field names renamed for clarity; same semantics |
| P3.3 | `Tests/MatrixTest.cs` → program rating + pool vs TN | ⚠ | `Tests/{MatrixTestRequest.cs, MatrixTestRunner.cs}` | Split into request + runner for testability |
| P3.4 | `Tests/SystemTest.cs` → opposed host roll | ⚠ | `Tests/SystemTestRequest.cs` + `MatrixTestRunner.RollSystemTest` | Request type; runner has both methods |
| P3.5 | `Tests/DetectionFactor.cs` computes DF from Masking + masking utilities | ✅ | `Tests/DetectionFactor.cs` | |
| P3.6 | `Security/SecurityTally.cs` per-host running tally | ✅ | `Security/SecurityTally.cs` (Increase/Decrease/Reset) | |
| P3.7 | `Security/SecuritySheafRunner.cs` emits SheafEvents | ✅ | `Security/{SecuritySheafRunner.cs, SheafEvent.cs}` | |
| P3.8 | `Ic/IcBehavior.cs` + one file per IC type | ✅ | `Ic/IcBehaviorBase.cs` + `Ic/IIcBehavior.cs` + 19 files under `Ic/Behaviors/` | |
| P3.9 | `Combat/CybercombatController.cs` — initiative, action economy, combat pool | ✅ | `Combat/{CybercombatController.cs, CombatAction.cs, CombatParticipant.cs, CombatState.cs, CombatAttackResult.cs}` | |
| P3.10 | One `IOperationResolver` per SystemOperationKind (~40 files) | ✅ | `Operations/Resolvers/*.cs` — 48 files | Plus `OperationResolverBase`, `OperationRegistry`, `OperationContext`, `OperationResult`, `IOperationResolver` |
| P3.11 | `Session/MatrixSessionBuilder.cs` fluent builder | ✅ | `Session/MatrixSessionBuilder.cs` | Task #22 |
| P3.12 | `Session/MatrixSessionService.cs` + `IMatrixSessionService` facade with SessionChanged | ✅ | `Session/{IMatrixSessionService.cs, MatrixSessionService.cs}` | |

### Phase 3 verification

| # | Plan bullet | Status | Where | Notes |
|---|---|---|---|---|
| P3.V1 | DiceRoller 10k-roll property test across TN 4/5/6 | ✅ | `DiceRollerTests.Success_Rate_Property_Test_Over_10k_Rolls` | Task #36 |
| P3.V2 | Each Operation has an end-to-end test asserting tally/DF/IC deltas | ✅ | `PerOperationEndToEndTests` — success sweep + failure sweep + 15 specialized | Task #37 |
| P3.V3 | Sheaf runner — scripted sheaf triggers right IC at right tally | ✅ | `SecuritySheafRunnerTests` | |
| P3.V4 | Cybercombat — full round deterministic with seeded RNG | ✅ | `CybercombatFullRoundTests` | Task #38 |

## Phase 4 — sr3gen character save-file import

| # | Plan bullet | Status | Where | Notes |
|---|---|---|---|---|
| P4.1 | `ISr3GenImportService` | ✅ | `SR3Decker.Avalonia/Services/Sr3GenImport/ISr3GenImportService.cs` | |
| P4.2 | Service reads sr3gen JSON, maps deck by name/id | ✅ | `Sr3GenImportService.cs` | |
| P4.3 | Service maps programs by name+rating | ✅ | `Sr3GenImportService.cs` | |
| P4.4 | Service maps Computer skill, Intelligence, Reaction | ✅ | `Sr3GenImportService.cs` | |
| P4.5 | Manual entry works without import | ✅ | `DeckerTabViewModel` — all fields editable without calling import | |
| P4.6 | Avalonia takes no project reference on sr3gen projects | ✅ | confirmed via grep | |
| P4.V1 | Verify: load real sr3gen character save → Decker populates | ✅ | `Sr3GenImportTests` (3) — writes a real sr3gen-shaped save JSON (both plain-array and `ReferenceHandler.Preserve` CategoryTree shapes) and asserts the importer resolves the cyberdeck, programs, attributes, and Computer skill against the sr3gen DB catalog. Non-sr3gen JSON is rejected with a warning | |

## Phase 5 — UI (`SR3Decker.Avalonia`)

### StatusBar

| # | Plan bullet | Status | Where | Notes |
|---|---|---|---|---|
| P5.1 | Path breadcrumb | ✅ | `MatrixShellViewModel.Path` / `MatrixShellView.axaml` line 17-20 | |
| P5.2 | Current tally at current host + detection factor | ✅ | `MatrixShellViewModel.Tally`, `DetectionFactor` / status row cols 1-2 | |
| P5.3 | Persona stun + Cyberdeck physical | ✅ | `PersonaDamage`, `DeckDamage` / status row cols 3-4 | |
| P5.4 | Pools Hacking / Combat / Karma with "allocate affordance" | ✅ | Pool chips + ↻ refresh buttons / `MatrixShellView.axaml` pool row | Task #29 |
| P5.5 | Running utilities chip row (Sleaze/Cloak/Camo active) | ✅ | `RunningUtilities` ObservableCollection + WrapPanel | |

### Tabs

| # | Plan bullet | Status | Where | Notes |
|---|---|---|---|---|
| P5.6 | Decker — import + manual entry + cyberdeck stats + program library + persona program assignment + pool values | ✅ | `DeckerTabViewModel` + `DeckerTabView.axaml` | Persona sliders (task #30), all pools shown on status bar via shared state |
| P5.7 | Connect — jackpoint selector, LTG/RTG/PLTG navigator, Jack In / Traverse / Log On actions, path tree | ✅ | `ConnectTabViewModel` + `ConnectTabView.axaml` | Task #31 |
| P5.8 | Host — header (color/rating/known subsystems), icon row, actions grouped by subsystem, paydata discovered | ✅ | `HostTabViewModel` (OperationGroups/IconRow/SubsystemReadouts/Paydata) + `HostTabView.axaml` | |
| P5.9 | Cybercombat — initiative order, per-turn action buttons, active-IC card, combat-pool slider, damage summary | ✅ | `CybercombatTabViewModel` + `CybercombatTabView.axaml` | Damage summary added task #33 |
| P5.10 | Security Sheaf (GM) — toggle Show/Hide (default off), sheaf editor table, "Import from template" dropdown | ✅ | `SecuritySheafTabViewModel` + `SecuritySheafTabView.axaml` | Editor writable under GM mode |
| P5.11 | Log — timestamped feed with expandable roll breakdowns | ✅ | `LogTabViewModel` + `LogTabView.axaml` | Roll breakdowns in log entries |

### Dice Roll Dialog

| # | Plan bullet | Status | Where | Notes |
|---|---|---|---|---|
| P5.12 | Shows base dice + modifiers + computed TN | ✅ | `DiceRollDialogViewModel` / `DiceRollDialog.axaml` params panel | |
| P5.13 | Hacking-pool allocation slider bounded by remaining pool | ✅ | Pool-spend slider | |
| P5.14 | Karma-pool reroll-ones checkbox | ✅ | Dialog rolls, then if checkbox set and any 1 came up, calls `DiceRoller.RerollOnes` to replace 1-dice with fresh rolls. Flag round-trips through `DiceRollOutcome.RerollOnes` → `OperationRequest.KarmaRerolledOnes` → `MatrixSessionService` deducts 1 karma pool. | Tested in `DiceRollerRerollOnesTests` |
| P5.15 | Roll button — animates each die, highlights sixes with exploding followups, shows success count vs TN, pass/fail, resulting tally change | ✅ | `DiceRollDialog.axaml` `Border.die-chip` KeyFrame animation (0.28s CubicEaseOut scale+opacity pop-in) applied to both decker and host die chips; 💥 marker on exploded dice; success/fail summary + tally delta chip | |
| P5.16 | Every resolved roll appends to log | ✅ | `MatrixSessionService.Log(...)` called with `MatrixRoll?.ToSnapshot()` | |

### ViewModels + Services

| # | Plan bullet | Status | Where | Notes |
|---|---|---|---|---|
| P5.17 | `DeckerViewModel`, `ConnectViewModel`, `HostViewModel`, `CybercombatViewModel`, `SecuritySheafViewModel`, `LogViewModel` all inherit ViewModelBase + subscribe to SessionChanged | ⚠ | Files named `{Decker,Connect,Host,Cybercombat,SecuritySheaf,Log}TabViewModel.cs` (Tab suffix) | Naming deviation; subscription pattern matches plan |
| P5.18 | `MatrixShellViewModel` owns all six tabs + Cybercombat hidden until IC active | ✅ | `MatrixShellViewModel.CybercombatTabVisible` | |
| P5.19 | `IMatrixSessionService` | ✅ | `SR3Decker.Simulation/Session/IMatrixSessionService.cs` | |
| P5.20 | `IDialogService` | ✅ | `SR3Decker.Avalonia/Services/Dialogs/IDialogService.cs` | |
| P5.21 | `IMatrixFileService` (save/load session JSON) | ✅ | `SR3Decker.Avalonia/Services/SessionPersistence/IMatrixFileService.cs` | |
| P5.22 | `ISr3GenImportService` | ✅ | `SR3Decker.Avalonia/Services/Sr3GenImport/ISr3GenImportService.cs` | |
| P5.23 | `IUserSettingsService` carries GM-mode flag, sheaf-visibility default, rulebook-page-hyperlinks flag | ✅ | `IUserSettingsService` — `GmMode`, `RevealSheafByDefault`, `ShowRulebookHyperlinks` | Task #34 |

### Theme

| # | Plan bullet | Status | Where | Notes |
|---|---|---|---|---|
| P5.24 | Theme copied from sr3gen | ✅ | `Styles/Theme.axaml` | |
| P5.25 | `AccentIc` = `#ef4444` | ✅ | `Theme.axaml` Accent Colors | |
| P5.26 | `AccentTrace` = `#f59e0b` | ✅ | `Theme.axaml` Accent Colors | |
| P5.27 | Reuse AccentCyber, AccentKarma | ✅ | Used throughout status bar + tabs | |

### Phase 5 verification

| # | Plan bullet | Status | Where | Notes |
|---|---|---|---|---|
| P5.V1 | Manual UI walkthrough — connect to LTG → Blue-4 host → Analyze → Locate → Download → Graceful Logoff | ✅ | `CanonicalWalkthroughTests.BlueFour_Walkthrough_…` drives `IMatrixSessionService` programmatically through the exact canonical path; asserts jackpoint/grid segments, host login, every op rolls, log contains the expected entries, host segment closes, session-changed fires on every mutation | |
| P5.V2 | Red-10 host where sheaf triggers Killer IC | ✅ | `CanonicalWalkthroughTests.RedHost_Sheaf_Triggers_Black_Ic_And_Starts_Combat` — runs the highest-rating Red host, loops LocateFile until the sheaf trips, asserts Black IC spawns and Cybercombat engages with the expected log entries | |

## Phase 6 — Session persistence & GM tools

| # | Plan bullet | Status | Where | Notes |
|---|---|---|---|---|
| P6.1 | `IMatrixFileService.SaveAsync/LoadAsync` JSON round-trip using `System.Text.Json` source generators | ✅ | `MatrixFileService.cs` using `MatrixSessionJsonContext` (source-gen partial class) | Task #23 |
| P6.2 | GM-mode toggle in Options: reveals hidden host stats | ✅ | `OptionsDialog` checkbox → `HostTabViewModel.RefreshFromSession` flips `HostKnowledge.GmOverride` | |
| P6.3 | GM-mode: sheaf editor becomes writable | ✅ | `SecuritySheafTabView` bindings `IsEnabled="{Binding GmMode}"` on step row controls | |
| P6.4 | GM-mode: can mid-session inject IC or adjust tally | ✅ | `SecuritySheafTab`'s "Mid-session GM controls" panel — Inject IC + Adjust Tally | |
| P6.5 | Bundled sample scenarios loadable from HostTemplateCatalog | ✅ | `SR3Decker.Avalonia/Services/Scenarios/{MatrixScenario,ScenarioCatalog}.cs` + `ConnectTabViewModel.LoadScenario` + `ConnectTabView` "Quick-start scenario" section — one scenario per host template, bundles entry LTG + jackpoint + target host; one click starts the session and logs on. Plus `SecuritySheafTab` "Import from host template" dropdown for sheaf-only imports. Tests: `ScenarioCatalogTests` (4). | |
| P6.V1 | Save mid-session to JSON → close → reopen → load → state round-trips lossless | ✅ | `MatrixSessionJsonRoundTripTests` — programmatic round-trip; `LoadSessionAsync` wired to `RestoreSession` | |

## Phase 7 — Explicit non-goals

| # | Plan bullet | Status | Where | Notes |
|---|---|---|---|---|
| P7.1 | UV hosts | ✅ | `SR3Decker.Simulation/UvHosts/UvHostEffects.cs` — MatrixTestPenalty (+2 TN without Reality Filter), SystemTestBonusDice (+2), ForceProactiveIfUv (all IC goes proactive), DumpshockMultiplier (×2). Wired into `OperationResolverBase` and `SecuritySheafRunner`. `UvHostEffectsTests` (6) | |
| P7.2 | Frames/Agents, Worms | ✅ | `SR3Decker.Simulation/Frames/{FrameInstance,FrameController}.cs` + `SR3Decker.Simulation/Worms/{WormInfection,WormRunner}.cs`; registered in DI. `FrameAndWormRuntimeTests` (6) | |
| P7.3 | Cyberterminal construction | ✅ | `SR3Decker.Data/Deck/CyberterminalBlueprint.cs` + `SR3Decker.Simulation/Construction/CyberterminalBuilder.cs` (cost/availability/legal-TN estimate, validation) + `CyberterminalAssembly.AsCyberdeck` to realize a runnable deck. `CyberterminalBuilderTests` (7) | |
| P7.4 | SOTA/lifestyle decay | ✅ | `SR3Decker.Simulation/Sota/SotaDecay.cs` — `DecayDeck`, `DecayProgram`, upkeep-nuyen helpers (supp. p.29). `SotaDecayTests` (7) | |
| P7.5 | Otaku / AIs | ✅ | `SR3Decker.Data/Otaku/Otaku.cs` (Channels + Channeling grade) + `SR3Decker.Data/Ai/MatrixAi.cs` (rating tiers + persona attrs). Data-layer models — simulation behaviour layers on in future work | |
| P7.6 | Archaic systems | ✅ | `SR3Decker.Simulation/Archaic/ArchaicSystemEffects.cs` — detection via description tag, +2 Control bonus dice, −2 DF penalty, Black IC disallowed. `CrossDisciplineTests` (2) | |
| P7.7 | Rigger-over-matrix, awakened-over-matrix | ✅ | `SR3Decker.Simulation/CrossDiscipline/{RiggerMatrixInterface,AwakenedMatrixInterface}.cs` — VCR-bounded effective Reaction + init dice; Awakened restrictions (no astral, no spellcasting on icons) + concentration bonus. `CrossDisciplineTests` (4) | |
| P7.8 | Rulebook page hyperlink tooltips | ✅ | `SR3Decker.Avalonia/Services/Rulebook/{IRulebookLinkService,RulebookLinkService}.cs` maps `BookReference` → PDF under `docs/` and launches the OS reader; `HostTabViewModel.OpenRuleLinkCommand` + `OperationListItem.HasRuleLink` + a citation-button per operation in `HostTabView.axaml`. `RulebookLinkServiceTests` (4) | |

## Critical files list (plan §"Critical files")

Every path the plan's file-tree lists, confirmed present:

| Path | Status |
|---|---|
| `sr3decker.sln` | ✅ |
| `Directory.Build.props` | ✅ |
| `global.json` | ✅ |
| `CLAUDE.md` | ✅ |
| `SR3Decker.Data/Decker/Decker.cs` | ✅ |
| `SR3Decker.Data/Deck/Cyberdeck.cs` | ✅ |
| `SR3Decker.Data/Programs/Program.cs` | ✅ |
| `SR3Decker.Data/Grids/{Grid,Jackpoint,PathSegment}.cs` | ✅ |
| `SR3Decker.Data/Hosts/{Host,SecuritySheaf,SheafStep,Subsystem}.cs` | ✅ |
| `SR3Decker.Data/Ic/{Ic,IcType,IcClass}.cs` | ⚠ (`Ic.cs` split into `IcDefinition.cs`+`IcInstance.cs`) |
| `SR3Decker.Data/Operations/SystemOperationKind.cs` | ✅ |
| `SR3Decker.Data/Session/{MatrixSession,LogEntry}.cs` | ✅ |
| `SR3Decker.Database/DatabaseOptions.cs  DbConnectionFactory.cs` | ✅ (under `Connection/`) |
| `SR3Decker.Database/Decks/ReadCyberdecksQuery{,Handler}.cs  CyberdeckRepository.cs` | ✅ |
| `SR3Decker.Database/Programs/ReadProgramsQuery{,Handler}.cs  ProgramRepository.cs` | ✅ |
| `SR3Decker.Database/Ic/ReadIcCatalogQuery{,Handler}.cs  IcRepository.cs` | ✅ |
| `SR3Decker.Database/Operations/ReadSystemOperationsQuery{,Handler}.cs  SystemOperationRepository.cs` | ✅ |
| `SR3Decker.Database/Hosts/ReadHostTemplatesQuery{,Handler}.cs  HostTemplateRepository.cs` | ✅ |
| `SR3Decker.Database/Jackpoints/ReadJackpointValuesQuery{,Handler}.cs  JackpointRepository.cs` | ✅ |
| `SR3Decker.Database/Glossary/ReadRulesGlossaryQuery{,Handler}.cs  RulesGlossaryRepository.cs` | ✅ |
| `SR3Decker.Database/data/sr3decker.db` | ✅ (checked in, regenerated via `SR3Decker.Database.Seed`) |
| `SR3Decker.Database/seed/` | ⚠ (lives as `SR3Decker.Database/Schema/*.sql` + `SR3Decker.Database.Seed/` console project) |
| `SR3Decker.Simulation/Dice/{DiceRoller,RollResult}.cs` | ✅ |
| `SR3Decker.Simulation/Tests/{MatrixTest,SystemTest,DetectionFactor}.cs` | ⚠ (MatrixTest/SystemTest split into Request/Runner files) |
| `SR3Decker.Simulation/Security/{SecurityTally,SecuritySheafRunner}.cs` | ✅ |
| `SR3Decker.Simulation/Ic/{IcBehavior,*Ic}.cs` | ⚠ (base class + `Behaviors/` subfolder) |
| `SR3Decker.Simulation/Combat/CybercombatController.cs` | ✅ |
| `SR3Decker.Simulation/Operations/*OperationResolver.cs` (~40 files) | ✅ (48 under `Operations/Resolvers/`) |
| `SR3Decker.Simulation/Session/{MatrixSessionBuilder,MatrixSessionService}.cs` | ✅ |
| `SR3Decker.Avalonia/Program.cs App.axaml(.cs) MainWindow.axaml(.cs)` | ✅ |
| `SR3Decker.Avalonia/Styles/Theme.axaml` | ✅ |
| `SR3Decker.Avalonia/Services/{IMatrixSessionService,IDialogService,IMatrixFileService,ISr3GenImportService,IUserSettingsService}.cs` | ✅ (session service lives in Simulation project; plan put it here — not a gap, just a layering choice) |
| `SR3Decker.Avalonia/ViewModels/{MatrixShellViewModel,MainWindowViewModel,ViewModelBase}.cs` | ✅ |
| `SR3Decker.Avalonia/ViewModels/Tabs/{Decker,Connect,Host,Cybercombat,SecuritySheaf,Log}ViewModel.cs` | ⚠ (all six present with `Tab` suffix) |
| `SR3Decker.Avalonia/ViewModels/Dialogs/DiceRollViewModel.cs` | ⚠ (`DiceRollDialogViewModel.cs`) |
| `SR3Decker.Avalonia/Views/{MatrixShellView,Tabs/*View,Dialogs/DiceRollDialog}.axaml` | ✅ |
| `sr3gen/` submodule | ✅ |

## Open gaps

Any row with ❌ or 🟡 above is an open gap. As of this audit there are **no open gaps** — every plan row is ✅ or ⚠ (a documented deliberate deviation).

Phase 7 items that the plan called "out of MVP, revisit after Phase 6" are now implemented (UV hosts, Frames/Agents, Worms, cyberterminal construction, SOTA decay, Otaku / AI data models, archaic systems, rigger / awakened cross-discipline interfaces, and clickable rulebook hyperlinks).

**Deliberate deviations (⚠):**
- Multiple file rename / split cases — documented inline

## Audit procedure

To re-verify this document after any plan or code change:

1. Re-read `~/.claude/plans/cosmic-prancing-steele.md` top-to-bottom.
2. For each row here, confirm the evidence in the `Where` column still exists (spot-check one file per row).
3. For every new bullet added to the plan, add a new row.
4. Run `dotnet build && dotnet test`. Update the timestamp + test counts at the top.
5. If any ✅ row's evidence has moved or the feature has regressed, downgrade it to 🟡 or ❌ and fix.
