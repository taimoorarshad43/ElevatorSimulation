using ElevatorSimulation.Domain.Entities;

namespace ElevatorSimulation.Domain.Interfaces;

/// <summary>
/// Pluggable per-step car routing (LOOK, SCAN, FCFS, ...). Implementations call the internal helpers on <see cref="Elevator"/>.
/// </summary>
public interface IElevatorRoutingStrategy
{
    void Step(Elevator elevator, int minFloor, int maxFloor);
}
