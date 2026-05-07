# Elevator Simulation Documentation

This project is a **.NET 8** elevator simulation engine with both CLI and HTTP API surfaces, plus a React frontend for visualization. Defaults are **3 elevators** on floors **0–9** (inclusive), with configurable elevator count, floor range, and energy model inputs. Time advances only when you run a simulation step; each step updates every elevator in lockstep.

## SDLC Documentation Set

Use this set as the primary planning/design artifact bundle (kept alongside code for easy updates during refactors):

- `documents/system-overview.md`
- `documents/domain-and-behavior.md`
- `documents/api-contract.md`
- `documents/testing-strategy.md`
- `documents/adr/README.md`

## Requirements covered

- Configurable elevator count (default `3`), capped at total floor count
- Configurable floor range (default `0–9`)
- Energy tracking per elevator and fleet total
- Configurable linear move energy model (`baseMoveEnergy + (capacity - 1) * energyPerAdditionalCapacityUnit`)
- Pluggable routing strategies (`Look`, `Scan`, `Sstf`)
- Person-first trip requests (`startFloor -> destinationFloor`)
- Discrete-time simulation via `step`
- Multiple concurrent requests (stops queued per car)
- Invalid floor requests return `false`
- A request with the same start/destination floor is rejected (`false`)
- Out of scope by design: emergency stop, real-time threading, and realistic door timing/safety systems

## Solution layout

| Path | Role |
|------|------|
| `ElevatorSimulation.Domain/` | Entities (`Elevator`, `Person`), enums, and **`IElevatorRoutingStrategy`** plus implementations (e.g. `LookRoutingStrategy`, `ScanRoutingStrategy`, `SstfRoutingStrategy`). |
| `ElevatorSimulation.Application/` | **`ElevatorController`**, **`IElevatorScheduler`**, and `NearestElevatorScheduler` (which car serves a person pickup). |
| `ElevatorSimulation.Api/` | ASP.NET Core API (`/api/simulation/*`) backed by stateful `SimulationHost`. |
| `ElevatorSimulation.Cli/` | Console entry point and command parsing. |
| `ElevatorSimulation.Tests/` | xUnit test project covering controller flow, scheduler behavior, and routing behavior. |
| `frontend/` | React + Three.js UI for configuration, stepping, and visualization. |

The solution file is [`ElevatorSimulation.sln`](./ElevatorSimulation.sln) and includes the .NET projects above; `frontend/` is an npm workspace folder outside the `.sln`.

## Running instructions

**Prerequisite:** [.NET 8 SDK](https://dotnet.microsoft.com/download) (`dotnet --version` should report 8.x).

**From the repository root:** `elevator_simulation/` (where `ElevatorSimulation.sln` lives).

1. Restore and build (optional; `dotnet run` restores as needed):

   ```bash
   dotnet restore
   dotnet build
   ```

2. Start the CLI (recommended):

   ```bash
   dotnet run --project ElevatorSimulation.Cli/ElevatorSimulation.Cli.csproj
   ```

   Or from the CLI project folder:

   ```bash
   cd ElevatorSimulation.Cli
   dotnet run
   ```

3. On startup the app prints a **text layout** of every floor (elevators, waiting people) and a per-elevator summary. At the `>` prompt, try `person 0 5` then `step` a few times to see the view update after each tick.

### CLI startup arguments (process / `dotnet run`)

These are **positional** arguments passed to the executable. They configure the simulation **before** the interactive `>` loop.

**Syntax:**

```bash
dotnet run --project ElevatorSimulation.Cli/ElevatorSimulation.Cli.csproj -- \
  [elevatorCount] [elevatorCapacity] [minFloor maxFloor] [baseMoveEnergy energyPerAdditionalCapacityUnit]
```

If you `cd ElevatorSimulation.Cli`, use:

```bash
dotnet run -- [same arguments as above]
```

**Rules:** you may pass **0, 1, 2, 4, or 6** numeric arguments only (not 3 or 5). Earlier arguments set values; later omitted arguments keep their defaults.

| Position | Name | Meaning |
|----------|------|--------|
| 1 | `elevatorCount` | How many elevators are created. Default: **3**. Must be **> 0** and **≤** number of floors (`maxFloor - minFloor + 1`). |
| 2 | `elevatorCapacity` | Max passengers per car. Default: **8** (see `Elevator.DefaultCapacity`). Must be **1–15** (`Elevator.MaxCapacity`). |
| 3 | `minFloor` | Lowest floor index in the building (inclusive). Default: **0**. |
| 4 | `maxFloor` | Highest floor index (inclusive). Default: **9**. Must be **greater than** `minFloor`. |
| 5 | `baseMoveEnergy` | Base energy consumed per **move step** (one floor) for a **1‑capacity** elevator in the linear model. Default: **1** (`LinearEnergyModel.DefaultBaseMoveEnergy`). Use **`.`** as decimal separator or a locale `dotnet` understands. |
| 6 | `energyPerAdditionalCapacityUnit` | Added to the per-step cost per **extra** capacity unit above 1: modeled as `baseMoveEnergy + (capacity - 1) * energyPerAdditionalCapacityUnit` per move step. Default: **1.5** (`LinearEnergyModel.DefaultEnergyPerAdditionalCapacityUnit`). |

**Examples:**

```bash
dotnet run --project ElevatorSimulation.Cli/ElevatorSimulation.Cli.csproj -- 5
dotnet run --project ElevatorSimulation.Cli/ElevatorSimulation.Cli.csproj -- 5 10
dotnet run --project ElevatorSimulation.Cli/ElevatorSimulation.Cli.csproj -- 5 10 0 99
dotnet run --project ElevatorSimulation.Cli/ElevatorSimulation.Cli.csproj -- 5 10 0 99 1.0 0.25
```

### Interactive CLI commands (after startup)

At the `>` prompt, commands take their **own** arguments (not the same as startup):

| Command | Arguments | Meaning |
|---------|-----------|--------|
| `person` | `<startFloor> <destinationFloor>` | Create a trip request. Floors must lie in `[minFloor, maxFloor]` from startup; start and destination must differ. |
| `step` | `[count]` | Advance **count** simulation ticks (default **1**). The building view refreshes after **each** tick. |
| `status` | _(none)_ | Redraw the text layout. |
| `json` | _(none)_ | Print full snapshot as JSON. |
| `help` / `quit` / `exit` | … | As listed below. |

Run tests at the solution root with:

```bash
dotnet test
```

### API and frontend quick start

Run API from solution root:

```bash
dotnet run --project ElevatorSimulation.Api/ElevatorSimulation.Api.csproj
```

Run frontend from `frontend/`:

```bash
npm install
npm run dev
```

Frontend uses `VITE_API_BASE_URL` if set, otherwise defaults to `http://localhost:5225`.

## CLI commands (details)

Commands are **case-insensitive** on the first word. Argument summary is in the **Interactive CLI commands** table above; `help` reprints the inline summary, and `quit` / `exit` ends the program.

There is **no** `algorithm` command and **no** startup prompt: the CLI wires a fixed **`LookRoutingStrategy`** and **`NearestElevatorScheduler`** in [`ElevatorSimulation.Cli/Program.cs`](./ElevatorSimulation.Cli/Program.cs).

## Architecture (current code)

- **`ElevatorController`** ([`ElevatorSimulation.Application`](./ElevatorSimulation.Application)) is the person-first API entrypoint. It tracks waiting queues, assignment, and aggregate step counters while running `Step()` on every elevator each tick.
- **`Person`** (`ElevatorSimulation.Domain`) tracks rider state (`InHall`, `InCar`, `Arrived`) and owns per-person timing (`WaitSteps`, `RideSteps`).
- **`IElevatorScheduler`** chooses which elevator serves a pickup request (`NearestElevatorScheduler`: pick the car **closest** to the call floor by absolute distance; ties favor the **lowest** elevator id).
- **`IElevatorRoutingStrategy`** implements how a single car moves each tick (`LookRoutingStrategy`, `ScanRoutingStrategy`, `SstfRoutingStrategy`). The CLI keeps `Look` as default; API config can mix strategies per elevator.
