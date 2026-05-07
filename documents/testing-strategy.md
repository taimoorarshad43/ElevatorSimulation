# Testing Strategy and Quality Gates

## Purpose

Define what this codebase validates today, what remains intentionally untested, and the minimum quality gates to maintain confidence while refactoring.

## Testing Goals

- Preserve deterministic simulation behavior across routing/scheduling/controller changes.
- Protect API contract semantics expected by frontend and CLI workflows.
- Catch regressions in capacity handling, floor validation, and timing/energy counters.

## Test Stack

- Framework: xUnit
- Runner: `Microsoft.NET.Test.Sdk`
- API integration: `Microsoft.AspNetCore.Mvc.Testing` (`WebApplicationFactory<Program>`)
- Coverage tooling package available: `coverlet.collector`

## Current Test Inventory

| Test File | Scope |
|---|---|
| `ElevatorControllerTests.cs` | Core orchestration: request handling, state transitions, capacity behavior, timing and energy counters |
| `NearestElevatorSchedulerTests.cs` | Scheduler nearest-elevator and tie-break logic |
| `ScanRoutingStrategyTests.cs` | SCAN routing behavior |
| `SstfRoutingStrategyTests.cs` | SSTF routing behavior |
| `SimulationApiTests.cs` | API integration: config/reset, stepping, invalid requests, mixed per-elevator strategy config |

## Execution Commands

From `elevator_simulation/`:

```bash
dotnet test
```

Run only tests project:

```bash
dotnet test ElevatorSimulation.Tests/ElevatorSimulation.Tests.csproj
```

Collect coverage (if needed in local analysis):

```bash
dotnet test ElevatorSimulation.Tests/ElevatorSimulation.Tests.csproj --collect:"XPlat Code Coverage"
```

## Suggested PR Quality Gates

Minimum for simulation logic changes:

- `dotnet test` passes.
- Any changed domain/application behavior has direct unit test coverage.
- API behavior changes include or update integration tests in `SimulationApiTests`.

Minimum for frontend contract changes:

- API compatibility verified against `frontend/src/types.ts`.
- Manual smoke: configure -> add person -> step -> reset in UI.

## Refactor-Focused Risk Areas

When optimizing for less bloat/greater efficiency, prioritize regression checks around:

- deterministic stepping order (`CountStep`, elevator stepping, board/unload sequencing)
- assignment behavior when elevators reach capacity
- floor-range and capacity validation
- per-elevator routing strategy selection via API config
- snapshot projection consistency (`SystemStateSnapshot` shape and semantics)

## Known Gaps (Intentional / Current)

- CLI command parser behavior is not unit tested.
- No dedicated frontend automated tests are currently in repository.
- No performance benchmarks or stress/load tests for very large floor/elevator counts.
- No CI workflow file currently visible in this workspace snapshot.

## Recommended Next Additions (Incremental)

1. Add `LookRoutingStrategy` explicit tests if not already present in a hidden branch.
2. Add a minimal CLI parser extraction + tests for command validation paths.
3. Add one contract snapshot test for API response shape stability.
4. Add a small perf baseline test (controller stepping N ticks with bounded assertions).

## Definition of Done for Behavioral Changes

- Behavior documented in `documents/domain-and-behavior.md` or ADR if design-level.
- Tests updated/added to encode the intended rule.
- API doc (`documents/api-contract.md`) updated if contract is affected.
