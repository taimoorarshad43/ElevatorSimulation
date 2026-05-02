using ElevatorSimulation.Application.Interfaces;
using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Requests;

namespace ElevatorSimulation.Application.Services;

public sealed class NearestElevatorScheduler : IElevatorScheduler
{
    public Elevator SelectElevator(IEnumerable<Elevator> elevators, HallRequest request)
    {
        return elevators
            .OrderBy(elevator => Math.Abs(elevator.CurrentFloor - request.Floor))
            .ThenBy(elevator => elevator.Id)
            .First();
    }
}
