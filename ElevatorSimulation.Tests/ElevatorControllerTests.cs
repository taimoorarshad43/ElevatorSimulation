using ElevatorSimulation.Application.Controllers;
using ElevatorSimulation.Application.Services;
using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Requests;
using ElevatorSimulation.Domain.Routing;

namespace ElevatorSimulation.Tests;

public class ElevatorControllerTests
{
    [Fact]
    public void HandleHallRequest_ReturnsFalse_ForInvalidFloor()
    {
        var controller = CreateController();

        var accepted = controller.HandleHallRequest(new HallRequest(99, Direction.Up));

        Assert.False(accepted);
    }

    [Fact]
    public void HandleCarRequest_ReturnsFalse_ForUnknownElevator()
    {
        var controller = CreateController();

        var accepted = controller.HandleCarRequest(new CarRequest(99, 2));

        Assert.False(accepted);
    }

    [Fact]
    public void HandleCarRequest_AddsStop_ForTargetElevator()
    {
        var controller = CreateController();

        var accepted = controller.HandleCarRequest(new CarRequest(1, 2));
        var statusLines = controller.GetStatusLines();

        Assert.True(accepted);
        Assert.Contains(statusLines, line => line.Contains("Elevator 1:") && line.Contains("stops=[2]"));
    }

    [Fact]
    public void Step_MovesElevatorTowardStop_AndClearsStopAtDestination()
    {
        var controller = CreateController();
        controller.HandleCarRequest(new CarRequest(1, 2));

        controller.Step();
        controller.Step();

        var statusLines = controller.GetStatusLines();

        Assert.Contains(statusLines, line => line.Contains("Elevator 1: floor=2"));
        Assert.Contains(statusLines, line => line.Contains("Elevator 1:") && line.Contains("stops=[-]"));
    }

    [Fact]
    public void HandlePersonRequest_EventuallyMovesPersonToArrived()
    {
        var controller = CreateController(elevatorCount: 1, elevatorCapacity: 2);

        var accepted = controller.HandlePersonRequest(0, 2);

        Assert.True(accepted);
        Assert.Equal(1, controller.WaitingPeopleCount);

        controller.Step();
        Assert.Equal(0, controller.WaitingPeopleCount);
        Assert.Equal(1, controller.RidingPeopleCount);

        controller.Step();
        controller.Step();

        Assert.Equal(0, controller.RidingPeopleCount);
        Assert.Equal(1, controller.ArrivedPeopleCount);
    }

    [Fact]
    public void FullElevator_QueuesWaitingPerson_UntilSpaceIsAvailable()
    {
        var controller = CreateController(elevatorCount: 1, elevatorCapacity: 1);

        Assert.True(controller.HandlePersonRequest(0, 5));
        controller.Step(); // board first person

        Assert.True(controller.HandlePersonRequest(0, 4));
        Assert.Equal(1, controller.WaitingPeopleCount);

        for (var i = 0; i < 20 && controller.WaitingPeopleCount > 0; i++)
        {
            controller.Step();
        }

        Assert.Equal(0, controller.WaitingPeopleCount);
        Assert.Equal(1, controller.RidingPeopleCount);
    }

    [Fact]
    public void BoardingAtStop_IgnoresRequestedDirection()
    {
        var controller = CreateController(elevatorCount: 1, elevatorCapacity: 2);

        Assert.True(controller.HandlePersonRequest(0, 5)); // up
        controller.Step(); // board first person at floor 0

        Assert.True(controller.HandlePersonRequest(2, 0)); // down

        controller.Step(); // move to floor 1
        controller.Step(); // move to floor 2 and board second person

        Assert.Equal(0, controller.WaitingPeopleCount);
        Assert.Equal(2, controller.RidingPeopleCount);
    }

    [Fact]
    public void HandlePersonRequest_ReturnsFalse_ForInvalidTrip()
    {
        var controller = CreateController(elevatorCount: 1, elevatorCapacity: 2);

        Assert.False(controller.HandlePersonRequest(10, 2));
        Assert.False(controller.HandlePersonRequest(2, 10));
        Assert.False(controller.HandlePersonRequest(3, 3));
    }

    private static ElevatorController CreateController(int elevatorCount = 3, int elevatorCapacity = 8)
        => new(new NearestElevatorScheduler(), new NearestStopRoutingStrategy(), elevatorCount, elevatorCapacity);
}
