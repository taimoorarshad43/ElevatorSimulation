using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Requests;

namespace ElevatorSimulation.Application.Interfaces;

public interface IElevatorScheduler
{
    Elevator SelectElevator(IEnumerable<Elevator> elevators, HallRequest request);
}