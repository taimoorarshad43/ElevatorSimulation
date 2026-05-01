using ElevatorSimulation.Core.Domain;

namespace ElevatorSimulation.Core.Contracts;

public interface IHallCallDispatchStrategy
{
    int SelectElevator(IReadOnlyList<Elevator> elevators, Request hallRequest);
}
