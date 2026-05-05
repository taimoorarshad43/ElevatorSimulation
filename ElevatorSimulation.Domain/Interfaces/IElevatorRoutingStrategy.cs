using ElevatorSimulation.Domain.Entities;

namespace ElevatorSimulation.Domain.Interfaces;

// Pluggable per-step car routing (LOOK, SCAN, FCFS, ...).
// Implementations call the internal helpers on Elevator.
public interface IElevatorRoutingStrategy
{
    void Step(Elevator elevator, int minFloor, int maxFloor);
}
