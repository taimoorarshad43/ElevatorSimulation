# Elevator Simulation API

## Purpose

This document is the single source of truth for API behavior, request/response contract details, and frontend integration assumptions.

## Quick Reference

### Base behavior

- The simulation is stateful and mutable in-memory.
- `POST /api/simulation/config` rebuilds the simulation using the provided configuration.
- `POST /api/simulation/reset` rebuilds using the currently active configuration.
- State payloads map directly to `SystemStateSnapshot`.

### Endpoint catalog

| Method | Path | Description | Success | Error |
|---|---|---|---|---|
| `GET` | `/api/simulation/state` | Current snapshot | `200` + `SystemStateSnapshot` | n/a |
| `GET` | `/api/simulation/config` | Current active simulation configuration | `200` + `SimulationConfiguration` | n/a |
| `POST` | `/api/simulation/config` | Apply configuration and rebuild simulation | `200` + `SystemStateSnapshot` | `400` for invalid config |
| `POST` | `/api/simulation/reset` | Rebuild simulation with current config | `200` + `SystemStateSnapshot` | n/a |
| `POST` | `/api/simulation/people` | Add one person trip request | `200` + `SystemStateSnapshot` | `400` for invalid trip |
| `POST` | `/api/simulation/steps` | Advance simulation by `count` steps | `200` + `SystemStateSnapshot` | `400` when `count <= 0` |

## Detailed Contract

### API characteristics

- Style: ASP.NET Core minimal API.
- State model: single in-memory mutable simulation instance.
- Serialization: enums serialized as strings (`JsonStringEnumConverter`).
- Concurrency: operations on simulation state are synchronized via `SimulationHost` lock.

### Base URL

- Local default from launch profile: `http://localhost:5225`
- Frontend fallback: `VITE_API_BASE_URL ?? "http://localhost:5225"`

### Request models

#### `POST /api/simulation/config`

```json
{
  "elevatorCount": 3,
  "elevatorCapacity": 8,
  "minFloor": 0,
  "maxFloor": 9,
  "baseMoveEnergy": 1.0,
  "energyPerAdditionalCapacityUnit": 1.5,
  "elevatorStrategies": ["Look", "Scan", "Sstf"]
}
```

Rules:

- `elevatorStrategies` is optional.
- If provided, list length must equal `elevatorCount` (strategy index == elevator id).
- Valid strategy values: `Look`, `Scan`, `Sstf`.
- Additional constraints are enforced by controller/domain constructors (capacity range, floor range ordering, elevator count bound).

#### `POST /api/simulation/people`

```json
{
  "startFloor": 2,
  "destinationFloor": 7
}
```

Rules:

- Floors must be within configured range.
- `startFloor` must differ from `destinationFloor`.

#### `POST /api/simulation/steps`

```json
{
  "count": 5
}
```

Rules:

- `count` must be greater than zero.

### Response models

#### `SystemStateSnapshot` (abbreviated)

```json
{
  "minFloor": 0,
  "maxFloor": 9,
  "controllerSteps": 10,
  "totalEnergyConsumed": 25.0,
  "totalWaitStepIncrements": 40,
  "totalRideStepIncrements": 30,
  "waitingPeopleCount": 2,
  "ridingPeopleCount": 1,
  "arrivedPeopleCount": 4,
  "elevators": [],
  "floors": [],
  "people": []
}
```

Frontend-critical fields:

- `controllerSteps`, `elevators[*].currentFloor`, `elevators[*].direction`, `elevators[*].state`
- `people[*].waitSteps`, `rideSteps`, `totalSteps`
- aggregate counters (`totalEnergyConsumed`, wait/ride increments)

### Error contract

Errors are currently returned as simple JSON objects:

```json
{ "error": "message text" }
```

Known cases:

- invalid trip request (`/people`)
- invalid step count (`/steps`)
- invalid configuration (`/config`, including strategy-length mismatch)

### Integration assumptions (frontend)

- Frontend expects enum values as strings matching:
  - `Direction`: `Down | Idle | Up`
  - `ElevatorState`: `Idle | Moving | OpeningDoors | ClosingDoors`
  - `PersonState`: `InHall | InCar | Arrived`
  - `RoutingStrategyType`: `Look | Scan | Sstf`
- Frontend keeps local strategy list aligned with `elevatorCount` before posting configuration.
- Non-2xx responses are surfaced by frontend as readable error messages via `payload.error`.

### Local CORS policy

Current API CORS allowlist includes:

- `http://localhost:5173`
- `http://127.0.0.1:5173`
- `http://localhost:4173`
- `http://127.0.0.1:4173`

Any additional origin requires API policy update.

### Compatibility guidance for refactors

- Treat response shape changes as breaking for frontend unless coordinated.
- Preserve endpoint paths and method semantics where possible.
- If introducing versioning later, prefer additive changes first (new fields/endpoints) before removing legacy fields.
