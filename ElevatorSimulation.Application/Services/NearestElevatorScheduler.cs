using ElevatorSimulation.Application.Interfaces;
using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Enums;

namespace ElevatorSimulation.Application.Services;

public sealed class NearestElevatorScheduler : IElevatorScheduler
{
    // Constructor
    // Selects the nearest elevator to the pickup floor.
    public Elevator SelectElevator(IEnumerable<Elevator> elevators, int requestFloor, Direction requestedDirection)
    {
        return elevators
            .OrderBy(elevator => Math.Abs(elevator.CurrentFloor - requestFloor))
            .ThenBy(elevator => elevator.Id)
            .First();
    }
}
