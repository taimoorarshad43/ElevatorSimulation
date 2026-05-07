using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Interfaces;

namespace ElevatorSimulation.Domain.Routing;

// Factory for creating routing strategies and is useful for when the API wants to add new routing strategies
public static class RoutingStrategyFactory
{
    public static IElevatorRoutingStrategy Create(RoutingStrategyType strategyType)
        => strategyType switch
        {
            RoutingStrategyType.Look => new LookRoutingStrategy(),
            RoutingStrategyType.Scan => new ScanRoutingStrategy(),
            RoutingStrategyType.Sstf => new SstfRoutingStrategy(),
            _ => throw new ArgumentOutOfRangeException(nameof(strategyType), strategyType, "Unsupported routing strategy.")
        };
}
