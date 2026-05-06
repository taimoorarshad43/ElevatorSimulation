using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Enums;

namespace ElevatorSimulation.Application.Interfaces;

public interface IElevatorScheduler
{
    Elevator SelectElevator(IEnumerable<Elevator> elevators, int requestFloor, Direction requestedDirection);
}