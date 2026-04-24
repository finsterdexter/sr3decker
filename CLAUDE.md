# SR3Decker

Shadowrun 3rd Edition Matrix simulator — GUI app that runs a decker through LTG/RTG/PLTG grids, logs onto hosts, executes security sheaves, and resolves Matrix Operations with visible dice rolls.

Rules references live in `docs/` (SR3 core rulebook + Matrix supplement). Architectural sibling project `sr3gen` (character generator) lives as a git submodule at `sr3gen/` and is used **read-only** — we share its SQLite DB, not its code.

## Scope

This program simulates the Matrix for a decker using the rules of SR3.

- The decker starts from the **Seattle** location (local jackpoint).
- Connecting to a host is a sequence of Matrix Operations:
  - If the target host is on the **Seattle LTG**, the decker performs `Logon to LTG` (Seattle) and then `Locate Host` to reach it.
  - If the target host is on a **different LTG / RTG / PLTG**, the decker must traverse the grid hierarchy — `Logon to LTG` → `Logon to RTG` → (additional RTG/LTG/PLTG hops as needed) → `Locate Host` → `Logon to Host`. Every hop is a Matrix Operation resolved with visible dice.
- When the decker connects to a host, that host has a **Security Sheaf** — either generated per SR3 rules or supplied by a GM user. Everything on the sheaf (IC of all types, triggered alerts, shutdowns, trace, etc.) is simulated using SR3 rules.
- **Paydata** is simulated per SR3 rules (browse/download/decrypt, value tables, pay-off).
- **All Matrix Operations** from the SR3 rules must be available to the user, not a curated subset.

## Projects

| Project | Purpose |
|---------|---------|
| `SR3Decker.Data` | Domain models (Decker, Cyberdeck, Program, Grid, Host, IC, SecuritySheaf, MatrixSession, …) |
| `SR3Decker.Database` | SQLite data access (Dapper). Reads sr3gen DB for decks/programs/IC; sidecar `sr3decker.db` for System Operations / host templates / sheaves |
| `SR3Decker.Simulation` | Dice, tests, operation resolvers, security-sheaf runner, cybercombat, MatrixSessionService facade |
| `SR3Decker.Avalonia` | Desktop UI — Avalonia 11.3 MVVM with DI |
| `SR3Decker.Simulation.Test` | xUnit — dice, ops, sheaf, IC behaviors |
| `SR3Decker.Database.Test` | xUnit — DB queries |

## Dependency Graph

```
SR3Decker.Data (no deps)
    ↑
SR3Decker.Database (depends on Data)
    ↑
SR3Decker.Simulation (depends on Database, Data)
    ↑
SR3Decker.Avalonia (depends on Simulation, Database, Data)
```

## Technical Stack

- .NET 10.0 (everything)
- SQLite with Dapper ORM
- Avalonia 11.3 (Fluent theme, Inter font)
- CommunityToolkit.Mvvm 8.4 (`[ObservableProperty]`, `[RelayCommand]` source generators)
- Microsoft.Extensions.DependencyInjection
- xUnit
- Nullable reference types enabled; `TreatWarningsAsErrors` on

## Data sources

**Primary DB**: `sr3gen/SR3Generator.Database/data/data_6d7b26801.db` (from the submodule). Linked via `<None Include>` in `SR3Decker.Database.csproj`, copied to every consumer's build output.

Tables read:
- `decks` — cyberdecks (MPCP/Persona, Hardening, Memory, Storage, IOSpeed, ResponseIncrease)
- `gear` filtered by `category_tree LIKE 'Programs > %'` — operational/special/offensive/defensive utilities, IC, frames, worms
- `books`, `rules_glossary` — references / in-app tooltips
- `gear_rated`, `gear_electronics` — supplementary gear metadata

**Sidecar DB** (Phase 2): `SR3Decker.Database/data/sr3decker.db` — for content genuinely not in sr3gen (System Operations with TN formulas, host templates, sheaf templates, jackpoint values, damage codes). Built from seed files in `SR3Decker.Database/seed/`.

**No static in-code catalogs.** All rule data lives in SQLite.

## Key Patterns (inherited from sr3gen)

- **Query/Handler (CQRS)**: `Read*Query` records + `Read*QueryHandler` classes (Dapper) for DB access
- **Cached-singleton Repository**: Repositories load once in their constructor, cache results in memory, registered as DI singletons
- **Service Facade + events**: `MatrixSessionService` wraps the builder, fires `SessionChanged` after every mutation, tab VMs subscribe
- **MVVM**: `ViewModelBase : ObservableObject`, source-generated properties/commands
- **Options**: `DatabaseOptions` via `IOptions<>` carries both DB paths

## Commands

```bash
dotnet build                                 # Build the solution
dotnet test                                  # Run all tests
dotnet run --project SR3Decker.Avalonia      # Launch the desktop app
dotnet watch run --project SR3Decker.Avalonia  # Launch with hot reload
```
