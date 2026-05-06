using ElevatorSimulation.Application.Controllers;
using ElevatorSimulation.Application.Services;
using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Routing;

namespace ElevatorSimulation.Tests;

public class ElevatorControllerTests
{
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
        Assert.Equal(3, controller.TotalControllerSteps);
        Assert.Equal(1, controller.TotalWaitStepIncrements);
        Assert.Equal(2, controller.TotalRideStepIncrements);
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

    [Fact]
    public void Step_IncrementsPersonWaitAndRideSteps()
    {
        var controller = CreateController(elevatorCount: 1, elevatorCapacity: 1);

        Assert.True(controller.HandlePersonRequest(2, 4));

        controller.Step(); // person waits at floor 2 while elevator moves 0->1
        Assert.Equal(1, controller.TotalWaitStepIncrements);
        Assert.Equal(0, controller.TotalRideStepIncrements);

        controller.Step(); // elevator reaches floor 2 and boards person
        controller.Step(); // person rides toward floor 4

        Assert.Equal(2, controller.TotalWaitStepIncrements);
        Assert.Equal(1, controller.TotalRideStepIncrements);
    }

    private static ElevatorController CreateController(int elevatorCount = 3, int elevatorCapacity = Elevator.DefaultCapacity)
        => new(new NearestElevatorScheduler(), new NearestStopRoutingStrategy(), elevatorCount, elevatorCapacity);
}
