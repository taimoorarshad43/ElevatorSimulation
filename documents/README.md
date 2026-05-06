# Elevator Simulation (CLI, layered + strategy)

This project is a **.NET 8** CLI elevator simulator. Defaults: **3 elevators** on floors **0–9** (inclusive), and supports configurable elevator count, floor range, and energy model inputs at startup. Time advances only when you run `step`; each step updates every elevator in lockstep.

## Requirements covered

- Configurable elevator count (default `3`), capped at total floor count
- Configurable floor range (default `0–9`)
- Energy tracking per elevator and fleet total
- Configurable linear move energy model (`baseMoveEnergy + (capacity - 1) * energyPerAdditionalCapacityUnit`)
- Person-first trip requests (`startFloor -> destinationFloor`)
- Discrete-time simulation via `step`
- Multiple concurrent requests (stops queued per car)
- Invalid floor requests return `false`
- A request for the **current floor** is a no-op and returns `true`
- Out of scope by design: doors, emergency stop, real-time threading

## Solution layout

| Path | Role |
|------|------|
| `ElevatorSimulation.Domain/` | Entities (`Elevator`, `Person`), enums, and **`IElevatorRoutingStrategy`** plus implementations (e.g. `LookRoutingStrategy`, `NearestStopRoutingStrategy`). |
| `ElevatorSimulation.Application/` | **`ElevatorController`**, **`IElevatorScheduler`**, and `NearestElevatorScheduler` (which car serves a person pickup). |
| `ElevatorSimulation.Cli/` | Console entry point and command parsing. |
| `ElevatorSimulation.Tests/` | xUnit test project covering controller flow, scheduler behavior, and routing behavior. |

The solution file is [`ElevatorSimulation.sln`](./ElevatorSimulation.sln) and includes the three projects above.

## Build and run

From the `elevator_simulation` directory:

```bash
dotnet restore
dotnet build
dotnet run --project ElevatorSimulation.Cli/ElevatorSimulation.Cli.csproj
```

Optional startup args:

```bash
dotnet run --project ElevatorSimulation.Cli/ElevatorSimulation.Cli.csproj -- [elevatorCount] [elevatorCapacity] [minFloor maxFloor] [baseMoveEnergy energyPerAdditionalCapacityUnit]
```

Run tests at the solution root with:

```bash
dotnet test
```

## CLI commands

Commands are **case-insensitive** on the first word.

- `status` — print each elevator status, fleet person counts, aggregate timing counters, and energy totals.
- `json` — print a full JSON snapshot, including global per-person timing (`people[*].waitSteps`, `rideSteps`, `totalSteps`).
- `person <startFloor> <destinationFloor>` — create a new person trip request.
- `step [count]` — advance the simulation by one step (default) or `count` steps.
- `help` — show the command summary.
- `quit` or `exit` — exit the program.

There is **no** `algorithm` command and **no** startup prompt: the CLI wires a fixed **`LookRoutingStrategy`** and **`NearestElevatorScheduler`** in [`ElevatorSimulation.Cli/Program.cs`](./ElevatorSimulation.Cli/Program.cs).

## Architecture (current code)

- **`ElevatorController`** ([`ElevatorSimulation.Application`](./ElevatorSimulation.Application)) is the person-first API entrypoint. It tracks waiting queues, assignment, and aggregate step counters while running `Step()` on every elevator each tick.
- **`Person`** (`ElevatorSimulation.Domain`) tracks rider state (`InHall`, `InCar`, `Arrived`) and owns per-person timing (`WaitSteps`, `RideSteps`).
- **`IElevatorScheduler`** chooses which elevator serves a pickup request (`NearestElevatorScheduler`: pick the car **closest** to the call floor by absolute distance; ties favor the **lowest** elevator id).
- **`IElevatorRoutingStrategy`** implements how a single car moves each tick (`LookRoutingStrategy` is used by the CLI). Another implementation, `NearestStopRoutingStrategy`, lives in the Domain project but is **not** selected by default in the CLI.
