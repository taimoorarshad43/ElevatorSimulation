using ElevatorSimulation.Core.Domain;

namespace ElevatorSimulation.Core.Routing;

public sealed class FcfsRoutingStrategy : RoutingStrategyBase
{
    private readonly LookRoutingStrategy _fallback = new();

    public override string Name => "fcfs";

    public override string Description =>
        "FCFS scaffold: currently routed via LOOK fallback until queue-order routing is implemented.";

    public override bool IsScaffolded => true;

    public override void Step(Elevator elevator, int minFloor, int maxFloor)
    {
        _fallback.Step(elevator, minFloor, maxFloor);
    }
}
