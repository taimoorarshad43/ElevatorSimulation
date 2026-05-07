# ADR-0002: Routing via Strategy Pattern + Scheduler Abstraction

- Status: Accepted
- Date: 2026-05-07

## Context

The system must support different elevator movement policies (`Look`, `Scan`, `Sstf`) and potentially different assignment policies in the future, without rewriting controller logic.

Hardcoding one movement algorithm into `Elevator` or `ElevatorController` would increase coupling and make experimentation expensive.

## Decision

Separate concerns with two abstractions:

- `IElevatorRoutingStrategy`: per-elevator movement policy, executed each tick by `Elevator.Step()`.
- `IElevatorScheduler`: person pickup assignment policy, executed by `ElevatorController`.

Current concrete implementations:

- Routing: `LookRoutingStrategy`, `ScanRoutingStrategy`, `SstfRoutingStrategy`
- Scheduling: `NearestElevatorScheduler`

API supports per-elevator routing strategy selection through configuration (`elevatorStrategies`), mapped by `RoutingStrategyFactory`.

## Consequences

Positive:

- New routing policies can be added with localized changes.
- Scheduler experimentation can happen independently from routing behavior.
- Testability improves through isolated strategy/scheduler tests.

Negative:

- More abstractions and wiring paths to maintain.
- Mixed strategy behavior can become harder to reason about without stronger observability.

## Extensions

- The simulation is intentionally discrete and stepped (`Step()` as the atomic progression unit), which keeps behavior deterministic and testable.
- Future extension: define a simulation clock unit for each step (for example, one step equals `1s` or `1ms`) so runtime semantics are explicit.
- Future extension: support variable elevator speed by allowing more motion per step per elevator (for example, `floorsPerStep` or a movement budget accumulator), while preserving deterministic ordering.
- Routing strategies should continue to decide direction/targets, while movement-speed policy determines how much distance can be traveled in one step.

## Notes for Upcoming Refactors

- Preserve deterministic tie-break rules in scheduler/routing tests.
- Add tests whenever introducing new strategy heuristics.
- Keep strategy APIs side-effect boundaries clear (`Step(elevator)` should remain predictable and bounded to one tick semantics).
