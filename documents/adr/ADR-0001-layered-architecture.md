# ADR-0001: Layered Architecture (Domain/Application/API+CLI)

- Status: Accepted
- Date: 2026-05-07

## Context

The solution needs to support multiple runtime surfaces (CLI and HTTP API with frontend integration) while keeping simulation logic testable, deterministic, and independent from delivery mechanisms.

Without separation, CLI/API concerns could leak into core behavior and make refactoring risky.

## Decision

Use a layered structure:

- `ElevatorSimulation.Domain`: entities, enums, routing/energy abstractions and implementations.
- `ElevatorSimulation.Application`: orchestration and scheduling (`ElevatorController`, `IElevatorScheduler`).
- `ElevatorSimulation.Api` and `ElevatorSimulation.Cli`: transport/presentation adapters over application layer.

Dependencies flow inward:

- API/CLI -> Application -> Domain
- Domain has no reference to Application/API/CLI.

## Consequences

Positive:

- Core behavior can be unit tested without web/console concerns.
- Same simulation engine can serve CLI and API use cases.
- Refactors are easier to scope by layer and dependency direction.

Negative:

- More project boundaries and mapping code (`SystemStateSnapshot`, contracts).
- Potential for duplication between CLI/API docs/config if not maintained.

## Extensions

- Keep simulation time and speed policies in domain/application layers, not in API/CLI transports.
- If introducing a simulation clock (`stepDuration`, virtual time), represent it as core model/configuration that both CLI and API consume.
- If adding variable elevator speed, encapsulate it in engine policy abstractions so transport layers only submit config and render state.

## Notes for Upcoming Refactors

- Preserve one-way dependency flow.
- Keep UI/transport logic out of domain/application internals.
- If introducing persistence or background processing, model it as application/service concerns, not domain coupling to infrastructure.
