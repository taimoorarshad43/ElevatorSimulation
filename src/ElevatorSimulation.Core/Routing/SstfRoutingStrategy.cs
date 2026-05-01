using ElevatorSimulation.Core.Domain;

namespace ElevatorSimulation.Core.Routing;

public sealed class SstfRoutingStrategy : RoutingStrategyBase
{
    private readonly LookRoutingStrategy _fallback = new();

    public override string Name => "sstf";

    public override string Description =>
        "SSTF scaffold: currently routed via LOOK fallback until shortest-seek-time-first behavior is implemented.";

    public override bool IsScaffolded => true;

    public override void Step(Elevator elevator, int minFloor, int maxFloor)
    {
        _fallback.Step(elevator, minFloor, maxFloor);
    }
}
