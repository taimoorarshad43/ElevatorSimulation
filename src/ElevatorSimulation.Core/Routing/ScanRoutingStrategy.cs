using ElevatorSimulation.Core.Domain;

namespace ElevatorSimulation.Core.Routing;

public sealed class ScanRoutingStrategy : RoutingStrategyBase
{
    public override string Name => "scan";

    public override string Description =>
        "SCAN sweeps to building boundaries and reverses there, even when no requests remain ahead.";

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
            if (elevator.Direction == Direction.Up && elevator.CurrentFloor >= maxFloor)
            {
                elevator.SetDirection(Direction.Down);
            }
            else if (elevator.Direction == Direction.Down && elevator.CurrentFloor <= minFloor)
            {
                elevator.SetDirection(Direction.Up);
            }
        }

        elevator.MoveOneFloor(minFloor, maxFloor);
    }
}
