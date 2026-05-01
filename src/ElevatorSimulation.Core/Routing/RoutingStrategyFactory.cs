using ElevatorSimulation.Core.Contracts;

namespace ElevatorSimulation.Core.Routing;

public sealed class RoutingStrategyFactory : IRoutingStrategyFactory
{
    private readonly Dictionary<string, Func<IElevatorRoutingStrategy>> _constructors = new(StringComparer.OrdinalIgnoreCase)
    {
        ["scan"] = static () => new ScanRoutingStrategy(),
        ["look"] = static () => new LookRoutingStrategy(),
        ["fcfs"] = static () => new FcfsRoutingStrategy(),
        ["sstf"] = static () => new SstfRoutingStrategy()
    };

    public IReadOnlyCollection<string> SupportedAlgorithms => _constructors.Keys.OrderBy(name => name).ToArray();

    public bool TryCreate(string algorithmName, out IElevatorRoutingStrategy strategy)
    {
        if (string.IsNullOrWhiteSpace(algorithmName))
        {
            strategy = null!;
            return false;
        }

        if (_constructors.TryGetValue(algorithmName.Trim(), out var constructor))
        {
            strategy = constructor();
            return true;
        }

        strategy = null!;
        return false;
    }
}
