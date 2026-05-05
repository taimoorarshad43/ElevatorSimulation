# Elevator Simulation (CLI, layered + strategy)

This project is a **.NET 8** CLI elevator simulator. Defaults: **3 elevators** on floors **0–9** (inclusive). Time advances only when you run `step`; each step updates every elevator in lockstep.

## Requirements covered

- 3 elevators serving floors `0–9`
- Hall calls (`up` / `down`) and in-car destination requests
- Discrete-time simulation via `step`
- Multiple concurrent requests (stops queued per car)
- Invalid floor requests return `false`
- A request for the **current floor** is a no-op and returns `true`
- Out of scope by design: capacity, doors, emergency stop, real-time threading

## Solution layout

| Path | Role |
|------|------|
| `ElevatorSimulation.Domain/` | Entities (`Elevator`), requests, enums, and **`IElevatorRoutingStrategy`** plus implementations (e.g. `LookRoutingStrategy`, `NearestStopRoutingStrategy`). |
| `ElevatorSimulation.Application/` | **`ElevatorController`**, **`IElevatorScheduler`**, and `NearestElevatorScheduler` (which car picks up a hall call). |
| `ElevatorSimulation.Cli/` | Console entry point and command parsing. |
| `ElevatorSimulation.Tests/` | Reserved for tests; **not implemented yet** (no test project in the solution). |

The solution file is [`ElevatorSimulation.sln`](./ElevatorSimulation.sln) and includes the three projects above.

## Build and run

From the `elevator_simulation` directory:

```bash
dotnet restore
dotnet build
dotnet run --project ElevatorSimulation.Cli/ElevatorSimulation.Cli.csproj
```

There is no test project wired into the solution yet, so `dotnet test` at the solution root does not run automated tests.

## CLI commands

Commands are **case-insensitive** on the first word.

- `status` — print each elevator’s id, floor, direction, and pending stops.
- `hall <floor> up|down` — register a hall call (`up` or `down`); the scheduler assigns an elevator.
- `dest <elevatorId> <floor>` — add a destination stop for a specific elevator.
- `step [count]` — advance the simulation by one step (default) or `count` steps.
- `help` — show the command summary.
- `quit` or `exit` — exit the program.

There is **no** `algorithm` command and **no** startup prompt: the CLI wires a fixed **`LookRoutingStrategy`** and **`NearestElevatorScheduler`** in [`ElevatorSimulation.Cli/Program.cs`](./ElevatorSimulation.Cli/Program.cs).

## Architecture (current code)

- **`ElevatorController`** ([`ElevatorSimulation.Application`](./ElevatorSimulation.Application)) holds the fleet, validates floors, forwards hall calls to the scheduler, and runs `Step()` on every elevator each tick.
- **`IElevatorScheduler`** chooses which elevator serves a **`HallRequest`** (`NearestElevatorScheduler`: pick the car **closest** to the call floor by absolute distance; ties favor the **lowest** elevator id).
- **`IElevatorRoutingStrategy`** implements how a single car moves each tick (`LookRoutingStrategy` is used by the CLI). Another implementation, `NearestStopRoutingStrategy`, lives in the Domain project but is **not** selected by default in the CLI.
