using ElevatorSimulation.Core.Domain;
using ElevatorSimulation.Core.Routing;

namespace ElevatorSimulation.Tests;

public sealed class RoutingStrategyTests
{
    [Fact]
    public void Look_ReversesWhenNoRequestsAhead()
    {
        var strategy = new LookRoutingStrategy();
        var elevator = new Elevator(0, 3, strategy, Direction.Up);
        elevator.TryAddRequest(new Request(1, RequestType.Destination));

        strategy.Step(elevator, 0, 9);

        Assert.Equal(Direction.Down, elevator.Direction);
        Assert.Equal(2, elevator.CurrentFloor);
    }

    [Fact]
    public void Scan_ContinuesTowardBoundaryWhenNoRequestsAhead()
    {
        var strategy = new ScanRoutingStrategy();
        var elevator = new Elevator(0, 3, strategy, Direction.Up);
        elevator.TryAddRequest(new Request(1, RequestType.Destination));

        strategy.Step(elevator, 0, 9);

        Assert.Equal(Direction.Up, elevator.Direction);
        Assert.Equal(4, elevator.CurrentFloor);
    }

    [Fact]
    public void Scan_ReversesAtBoundaryAfterSweep()
    {
        var strategy = new ScanRoutingStrategy();
        var elevator = new Elevator(0, 9, strategy, Direction.Up);
        elevator.TryAddRequest(new Request(1, RequestType.Destination));

        strategy.Step(elevator, 0, 9);

        Assert.Equal(Direction.Down, elevator.Direction);
        Assert.Equal(8, elevator.CurrentFloor);
    }
}
