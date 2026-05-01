using ElevatorSimulation.Core.Domain;

namespace ElevatorSimulation.Core.Contracts;

public interface IElevatorRoutingStrategy
{
    string Name { get; }

    string Description { get; }

    bool IsScaffolded { get; }

    void Step(Elevator elevator, int minFloor, int maxFloor);
}
