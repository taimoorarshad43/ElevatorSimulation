using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Routing;

namespace ElevatorSimulation.Tests;

public class NearestStopRoutingStrategyTests
{
    [Fact]
    public void Step_WithNoStops_KeepsElevatorIdle()
    {
        var strategy = new NearestStopRoutingStrategy();
        var elevator = new Elevator(0, 3, strategy);

        strategy.Step(elevator, 0, 9);

        Assert.Equal(3, elevator.CurrentFloor);
        Assert.Equal(Direction.Idle, elevator.Direction);
    }

    [Fact]
    public void Step_MovesTowardNearestStop_AndRemovesStopWhenReached()
    {
        var strategy = new NearestStopRoutingStrategy();
        var elevator = new Elevator(0, 5, strategy);
        elevator.AddStop(6, 0, 9);
        elevator.AddStop(2, 0, 9);

        strategy.Step(elevator, 0, 9);

        Assert.Equal(6, elevator.CurrentFloor);
        Assert.Equal(Direction.Up, elevator.Direction);
        Assert.DoesNotContain(6, elevator.Stops);
        Assert.Contains(2, elevator.Stops);
    }
}
