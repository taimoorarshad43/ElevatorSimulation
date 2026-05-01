using ElevatorSimulation.Core.Domain;

namespace ElevatorSimulation.Core.Routing;

public sealed class LookRoutingStrategy : RoutingStrategyBase
{
    public override string Name => "look";

    public override string Description =>
        "LOOK serves requests in the current direction and reverses at the furthest pending request.";

    public override void Step(Elevator elevator, int minFloor, int maxFloor)
    {
        if (PrepareDirectionAndStopIfNeeded(elevator))
        {
            return;
        }

        if (elevator.Direction == Direction.Idle)
        {
            return;
        }

        if (!elevator.HasRequestsAhead(elevator.Direction))
        {
            elevator.SetDirection(elevator.Direction == Direction.Up ? Direction.Down : Direction.Up);
        }

        elevator.MoveOneFloor(minFloor, maxFloor);
    }
}
