# Elevator Simulation Documentation Playbook

## Objective

The goal of this project was to help an architecture team simulate an elevator system to test for safety and compliance.

To that end, this simulation was designed to help the architecture team test the safety and compliance of the elevator system.

## Safety and Compliance

We define safety as the elevator not breaking certain invariants. For example, the elevator should not be able to move to a floor that is out of bounds. It will always open doors and close doors before moving to the next floor. Elevators have a max capacity and will not allow more people to enter than the capacity.

When it comes to compliance, we leave the definition of compliance to the architecture team via the aid of the simulation via time SLAs. The architecure team can the floors of the high rise, the number of elevators, the capacity of the elevators, and the routing strategies to use. By default, we use LOOK routing strategy for the elevators which on average reduces the average wait time for a person.

However, the architecture team can also define their own SLAs and use the simulation to test for compliance. The simulation will provide the per person wait time and ride time as well as total wait and ride time. The simulation also tracks energy consumption for the elevator system as well as per elevator energy consumption.

Later additions can allow for variable speeds to the elevators, different routing strategies, and different energy models.

## Routing Strategies

There are currently three routing strategies: LOOK, SCAN, and SSTF. 

LOOK is the default and will pick up passengers from the current floor and move to the next floor in the direction of the nearest stop but only go so far as the highest floor a request was made and the lowest floor a request was made. SCAN does is similar to LOOK but will go to the highest and lowest floor of the building. Lastly SSTF will pick up passengers from the current floor and move to the next floor in the direction of the nearest stop but will go to the nearest stop first and then continue to the next nearest stop.

## Product Overview

The primary product is the simulation engine which is a .NET 8 console application that can be run from the command line. It can also be run as a API which can be used to control the simulation from a frontend.

The simulation engine can be run and viewed in the CLI. For the API, the simulation can be controlled from a frontend. We've included both options in this project.

## Tool Choice

For the simulation engine we choose a C# implementation for the core simulation logic. It allow for good OOP principles, seperation of concerns, and later extensibility.

For the API, we chose to use ASP.NET Core 8 with a React frontend. A C# API allows for easy integration with the simulation engine and a React frontend allows for a good user experience as well as separation of concerns.

In the React frontend, we chose to use Three.js for the 3D visualization. Three.js is a popular library for 3D graphics and is easy to use. It also allows for a good user experience as well as separation of concerns.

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

## Documentation Map (`documents/`)

Use these as the canonical internal docs set:

- [`documents/high-level-overview.md`](./documents/high-level-overview.md): domain/behavior deep dive, including core model, invariants, and sequence/state diagrams.
- [`documents/system-overview.md`](./documents/system-overview.md): architecture-level summary of components, boundaries, runtime flows, and refactor watchlist.
- [`documents/api.md`](./documents/api.md): complete API reference (quick endpoint catalog + detailed request/response/error contract).
- [`documents/testing-strategy.md`](./documents/testing-strategy.md): test coverage approach, quality gates, risk areas, and execution commands.
- [`documents/design-decisions.md`](./documents/design-decisions.md): rationale/tradeoffs behind key design choices (OOP boundaries, step-time model, extensibility choices).
- [`documents/full-class-diagram.md`](./documents/full-class-diagram.md): full Mermaid class diagram of the main types and relationships.

## Architectural Overview

High-level component boundaries and interactions:

- `ElevatorSimulation.Domain`: entities, enums, routing strategy interfaces/implementations, energy model.
- `ElevatorSimulation.Application`: orchestration and scheduling (`ElevatorController`, `IElevatorScheduler`).
- `ElevatorSimulation.Api`: stateful in-memory simulation host and HTTP endpoints.
- `ElevatorSimulation.Cli`: interactive console adapter over application logic.
- `frontend`: React + Three.js visualization and runtime controls.

## Getting Started / Tutorials

To run the simulation, you can use the CLI or the API.

You'll need to have .NET 8 and Node.js installed to run the simulation.

### API + ReactFrontend

1. From `elevator_simulation/`, start the API:

```bash
dotnet run --project ElevatorSimulation.Api/ElevatorSimulation.Api.csproj
```

2. In a second terminal, start the frontend:

```bash
cd frontend
npm install
npm run dev
```

3. Open the frontend URL (`http://localhost:5173`), click **Add Trip**, then **Step x1**.
4. Confirm you see:
   - `controllerSteps` increasing
   - elevator motion updates
   - people moving through `InHall -> InCar -> Arrived`

From the UI, you can configure the simulation, add people, and step the simulation or set it to "auto".

CLI tutorial (optional):

```bash
dotnet run --project ElevatorSimulation.Cli/ElevatorSimulation.Cli.csproj
```

CLI with startup configuration (elevator count, capacity, floor range, and energy model):

```bash
dotnet run --project ElevatorSimulation.Cli/ElevatorSimulation.Cli.csproj -- \
  [elevatorCount] [elevatorCapacity] [minFloor maxFloor] [baseMoveEnergy energyPerAdditionalCapacityUnit]
```

Startup argument rules:

- Allowed argument counts are `0`, `1`, `2`, `4`, or `6` (not `3` or `5`).
- Defaults are used for omitted trailing values.
- `elevatorCount` must be `> 0` and cannot exceed total floors (`maxFloor - minFloor + 1`).
- `elevatorCapacity` must be between `1` and `15`.
- `minFloor` must be less than `maxFloor`.

Startup argument reference:

| Position | Name | Default | Meaning |
|---|---|---|---|
| 1 | `elevatorCount` | `3` | Number of elevators created |
| 2 | `elevatorCapacity` | `8` | Capacity per elevator |
| 3 | `minFloor` | `0` | Lowest floor (inclusive) |
| 4 | `maxFloor` | `9` | Highest floor (inclusive) |
| 5 | `baseMoveEnergy` | `1.0` | Base per-move energy cost |
| 6 | `energyPerAdditionalCapacityUnit` | `1.5` | Added per-move energy per capacity unit above 1 |

Examples:

```bash
# Defaults
dotnet run --project ElevatorSimulation.Cli/ElevatorSimulation.Cli.csproj

# 5 elevators, default capacity/floors/energy
dotnet run --project ElevatorSimulation.Cli/ElevatorSimulation.Cli.csproj -- 5

# 5 elevators, capacity 10
dotnet run --project ElevatorSimulation.Cli/ElevatorSimulation.Cli.csproj -- 5 10

# 5 elevators, capacity 10, floors 0..99
dotnet run --project ElevatorSimulation.Cli/ElevatorSimulation.Cli.csproj -- 5 10 0 99

# Full configuration (including energy model)
dotnet run --project ElevatorSimulation.Cli/ElevatorSimulation.Cli.csproj -- 5 10 0 99 1.0 0.25
```

Then run:



```text
person [startFloor] [destinationFloor]
step [count]
status
json
```

Adding a person puts a person on the floor and will be picked up by the nearest elevator.

Use step to advance the simulation by one step or multiple steps with the count parameter.

For the CLI there is not auto step functionality. You must manually step the simulation by one step or multiple steps with the count parameter.

Interaction model:

- Frontend and CLI are control surfaces.
- API wraps one in-memory simulation instance.
- Application coordinates tick progression (`Step()`).
- Domain contains deterministic movement/assignment behavior.

Detailed architecture docs:

- `documents/system-overview.md`
- `documents/high-level-overview.md`
- `documents/full-class-diagram.md`

## API / Reference Guides

Canonical API contract and reference:

- `documents/api.md`

Key references:

- Snapshot shape: `ElevatorSimulation.Application/Models/SystemStateSnapshot.cs`
- API routes: `ElevatorSimulation.Api/Program.cs`
- Frontend API client: `frontend/src/simulationApi.ts`
- Frontend types: `frontend/src/types.ts`

## Usage Examples

Configure simulation:

```bash
curl -X POST "http://localhost:5225/api/simulation/config" \
  -H "Content-Type: application/json" \
  -d '{
    "elevatorCount": 3,
    "elevatorCapacity": 8,
    "minFloor": 0,
    "maxFloor": 9,
    "baseMoveEnergy": 1.0,
    "energyPerAdditionalCapacityUnit": 1.5,
    "elevatorStrategies": ["Look", "Scan", "Sstf"]
  }'
```

Add a person trip:

```bash
curl -X POST "http://localhost:5225/api/simulation/people" \
  -H "Content-Type: application/json" \
  -d '{
    "startFloor": 0,
    "destinationFloor": 6
  }'
```

Advance five ticks:

```bash
curl -X POST "http://localhost:5225/api/simulation/steps" \
  -H "Content-Type: application/json" \
  -d '{
    "count": 5
  }'
```

Read current state:

```bash
curl "http://localhost:5225/api/simulation/state"
```

## Troubleshooting / FAQ

### Frontend cannot reach API

- Check API is running on `http://localhost:5225`.

### `POST /api/simulation/people` returns `400`

- Floors may be outside configured range.
- `startFloor` and `destinationFloor` cannot be equal.

### `POST /api/simulation/steps` returns `400`

- `count` must be greater than zero.

### `POST /api/simulation/config` returns `400`

- `elevatorStrategies` length must equal `elevatorCount` when provided.
- Capacity/floor constraints may be invalid (for example, `minFloor >= maxFloor`).

### CLI appears "paused"

- Simulation is step-based by design. State changes only when you run `step`.

