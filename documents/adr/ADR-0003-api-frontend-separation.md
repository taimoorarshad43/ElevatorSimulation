# ADR-0003: Stateful In-Memory API Boundary for Frontend Control

- Status: Accepted
- Date: 2026-05-07

## Context

The frontend requires a simple way to:

- read current simulation state
- configure/reset simulation
- add trip requests and step the simulation

A direct frontend-to-domain integration is not possible, and embedding simulation logic in frontend would duplicate business behavior.

## Decision

Expose simulation operations through `ElevatorSimulation.Api` as a stateful in-memory host (`SimulationHost`) with a concise endpoint set under `/api/simulation/*`.

The frontend interacts only through HTTP contract:

- state/config reads
- configuration updates
- reset
- person request
- step N ticks

`SimulationHost` serializes access with a lock to keep behavior deterministic for concurrent API calls.

## Consequences

Positive:

- Frontend remains thin and focused on visualization/control UX.
- Domain/application logic remains server-side and reusable.
- Contract-based integration enables backend refactors with stable API shape.

Negative:

- Single-process in-memory state is not durable or horizontally scalable.
- Contract changes can break frontend if not coordinated.
- CORS and local URL configuration become operational concerns.

## Extensions

- If simulation time becomes explicit, expose clock-related configuration through API (for example, `stepDurationMs`) so clients can reason about speed consistently.
- If per-elevator variable speed is added, extend configuration and snapshot contracts with a stable shape (for example, `elevatorSpeedProfile` or per-elevator movement rate fields).
- Keep step semantics backward compatible: existing clients should still be able to call `POST /api/simulation/steps` with deterministic behavior even as time/speed metadata evolves.

## Notes for Upcoming Refactors

- Preserve `SystemStateSnapshot` semantics unless explicitly versioning.
- If multi-session support is needed, introduce simulation instance identity and persistence strategy.
- Consider OpenAPI generation and schema validation if contract complexity grows.
