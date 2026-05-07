# Elevator Simulation API

This API exposes a single in-memory simulation instance for frontend visualization and control.

For complete contract details and compatibility guidance, use `documents/api-contract.md` as the canonical document. This file is a quick reference.

## Base behavior

- The simulation is stateful and mutable in-memory.
- `POST /api/simulation/config` rebuilds the simulation using the provided configuration.
- `POST /api/simulation/reset` rebuilds using the currently active configuration.
- State payloads map directly to `SystemStateSnapshot`.

## Endpoints

### `GET /api/simulation/state`
Returns the current simulation snapshot.

### `GET /api/simulation/config`
Returns the currently active simulation configuration.

### `POST /api/simulation/config`
Apply configuration and reset simulation.

Request body:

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

`elevatorStrategies` is optional. If provided, it must contain one strategy per elevator (`elevatorCount` length), in elevator-id order.
Supported values: `Look`, `Scan`, `Sstf`.

Response: `200 OK` with full simulation snapshot.

### `POST /api/simulation/reset`
Reset to a fresh simulation using the current configuration.

Response: `200 OK` with full simulation snapshot.

### `POST /api/simulation/people`
Submit one person trip request.

Request body:

```json
{
  "startFloor": 2,
  "destinationFloor": 7
}
```

Response:
- `200 OK` with full simulation snapshot on accepted request
- `400 Bad Request` when the trip is invalid

### `POST /api/simulation/steps`
Advance simulation by `count` ticks.

Request body:

```json
{
  "count": 5
}
```

Response:
- `200 OK` with full simulation snapshot
- `400 Bad Request` if `count <= 0`

## Snapshot fields useful for frontend animation

- `controllerSteps`: total elapsed ticks.
- `elevators[*].currentFloor`: animation position.
- `elevators[*].direction`: movement direction.
- `elevators[*].state`: door/motion state for sprite transitions.
- `elevators[*].energyConsumed`: per-car accumulated energy.
- `totalEnergyConsumed`: fleet accumulated energy.
- `people[*].waitSteps`, `people[*].rideSteps`, `people[*].totalSteps`: SLA-oriented metrics.
