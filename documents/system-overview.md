# Elevator Simulation System Overview

## Document Purpose

This document is the architecture-level entry point for engineers working in this repository. It captures current scope, system boundaries, runtime flows, and design constraints so refactoring can stay intentional and traceable.

## Problem Statement

Model a deterministic, step-based elevator system that can be controlled via CLI and HTTP API, then visualized in a React frontend.

## Scope

- Multi-elevator simulation within configurable floor bounds.
- Person trip requests (`startFloor -> destinationFloor`) with assignment and transport lifecycle.
- Pluggable per-elevator routing strategies (`Look`, `Scan`, `Sstf`).
- Configurable linear movement energy model.
- Two execution surfaces:
  - local CLI loop
  - stateful in-memory HTTP API for frontend control

## Non-Goals (Current)

- Real-time async dispatching or multithreaded simulation internals.
- Persistence (database/event store) of simulation history.
- Production-grade authz/authn and multi-tenant API sessions.
- Elevator sub-systems like emergency handling, sensors, door safety timing realism.

## Repository Boundaries

| Path | Responsibility |
|---|---|
| `ElevatorSimulation.Domain` | Core entities, enums, routing interfaces/implementations, energy model |
| `ElevatorSimulation.Application` | Orchestration (`ElevatorController`) and scheduling (`IElevatorScheduler`) |
| `ElevatorSimulation.Api` | Minimal API endpoints and stateful `SimulationHost` |
| `ElevatorSimulation.Cli` | Interactive command loop for manual simulation driving |
| `ElevatorSimulation.Tests` | Unit and integration tests (including API integration via `WebApplicationFactory`) |
| `frontend` | React + Three.js visualization and API client |

## High-Level Architecture

```mermaid
flowchart LR
    UI[React Frontend] -->|HTTP JSON| API[ElevatorSimulation.Api]
    CLI[ElevatorSimulation.Cli] --> APP[ElevatorSimulation.Application]
    API --> HOST[SimulationHost]
    HOST --> APP
    APP --> DOMAIN[ElevatorSimulation.Domain]
    UI -.configure/step/add person.-> API
```

## Core Runtime Flows

### 1) API startup

- `ElevatorSimulation.Api/Program.cs` configures:
  - singleton `SimulationHost`
  - CORS for local frontend ports
  - JSON enum serialization as strings
- `SimulationHost` initializes default `SimulationConfiguration` and builds `ElevatorController`.

### 2) Person request handling

- Request enters via:
  - CLI command: `person <startFloor> <destinationFloor>`
  - API endpoint: `POST /api/simulation/people`
- `ElevatorController.HandlePersonRequest(...)` validates floors/trip, creates `Person`, queues by floor, and attempts assignment via `IElevatorScheduler`.

### 3) Simulation stepping

- Triggered by:
  - CLI command: `step [count]`
  - API endpoint: `POST /api/simulation/steps`
- `ElevatorController.Step()`:
  - increments system/person timing counters
  - steps each elevator
  - unloads/boards at `OpeningDoors`
  - re-runs assignment for waiting riders

### 4) Read model/snapshot

- `ElevatorController.GetSystemState()` projects current domain state to `SystemStateSnapshot`.
- Snapshot powers both CLI rendering and frontend visualization.

## Configuration Surface

- Controller defaults (count/floor range) come from `ElevatorController` constants.
- Energy defaults come from `LinearEnergyModel` constants.
- API config endpoint supports per-elevator strategy list (`elevatorStrategies`) and validates list length against `elevatorCount`.
- Frontend API base URL is `VITE_API_BASE_URL` (falls back to `http://localhost:5225`).

## Current Constraints and Tradeoffs

- API hosts a single in-memory simulation (simple and fast, but no durable state).
- `SimulationHost` uses a lock for thread-safe API operations.
- CORS allowlist is local-dev oriented and requires updates for non-local deployment hosts.
- CLI currently uses a fixed scheduler/strategy wiring and can diverge from API-based strategy mixes.

## Refactor Watchlist

While optimizing for efficiency and less bloat, keep these invariants stable:

- Deterministic step semantics (no hidden background ticks).
- `SystemStateSnapshot` field contract shape for frontend compatibility.
- Strategy selection behavior and tie-break semantics.
- Validation behavior for invalid trips/configurations.

Extension direction already captured in ADRs:

- Keep simulation time represented as discrete steps.
- Optionally define explicit step duration (`stepDurationMs`) later.
- Support variable elevator speed later via movement-per-step policies while preserving deterministic tick ordering.

## Related Documents

- `documents/domain-and-behavior.md`
- `documents/api-contract.md`
- `documents/testing-strategy.md`
- `documents/adr/`
