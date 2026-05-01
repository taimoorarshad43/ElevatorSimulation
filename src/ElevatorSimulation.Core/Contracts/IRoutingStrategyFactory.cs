namespace ElevatorSimulation.Core.Contracts;

public interface IRoutingStrategyFactory
{
    IReadOnlyCollection<string> SupportedAlgorithms { get; }

    bool TryCreate(string algorithmName, out IElevatorRoutingStrategy strategy);
}
