using ElevatorSimulation.Application.Controllers;
using ElevatorSimulation.Application.Services;
using ElevatorSimulation.Domain.Energy;
using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Interfaces;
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
        controller.Step();
        controller.Step();

        Assert.Equal(0, controller.RidingPeopleCount);
        Assert.Equal(1, controller.ArrivedPeopleCount);
        Assert.Equal(5, controller.TotalControllerSteps);
        Assert.Equal(1, controller.TotalWaitStepIncrements);
        Assert.Equal(4, controller.TotalRideStepIncrements);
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

        controller.Step(); // close doors at floor 0
        controller.Step(); // move to floor 1
        controller.Step(); // move to floor 2
        controller.Step(); // open doors and board second person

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

        controller.Step(); // elevator reaches floor 2
        controller.Step(); // doors open and person boards
        controller.Step(); // doors close while person is in-car

        Assert.Equal(3, controller.TotalWaitStepIncrements);
        Assert.Equal(1, controller.TotalRideStepIncrements);
    }

    [Fact]
    public void ElevatorState_TransitionsThroughDoorSequenceBeforeNextMove()
    {
        var controller = CreateController(elevatorCount: 1, elevatorCapacity: 2);
        Assert.True(controller.HandlePersonRequest(0, 3));

        controller.Step(); // open doors at pickup floor
        Assert.Equal(ElevatorState.OpeningDoors, controller.GetSystemState().Elevators[0].State);

        controller.Step(); // close doors
        Assert.Equal(ElevatorState.ClosingDoors, controller.GetSystemState().Elevators[0].State);

        controller.Step(); // move away from pickup floor
        Assert.Equal(ElevatorState.Moving, controller.GetSystemState().Elevators[0].State);
        Assert.Equal(1, controller.GetSystemState().Elevators[0].CurrentFloor);
    }

    [Fact]
    public void HandlePersonRequest_UsesConfiguredFloorRange()
    {
        var controller = CreateController(elevatorCount: 1, elevatorCapacity: 2, minFloor: -2, maxFloor: 4);

        Assert.True(controller.HandlePersonRequest(-2, 4));
        Assert.False(controller.HandlePersonRequest(-3, 1));
        Assert.False(controller.HandlePersonRequest(1, 5));
    }

    [Fact]
    public void Constructor_Throws_WhenElevatorCountExceedsFloorCount()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            CreateController(elevatorCount: 6, minFloor: 0, maxFloor: 4));

        Assert.Equal("elevatorCount", exception.ParamName);
    }

    [Fact]
    public void Constructor_AllowsElevatorCountEqualToFloorCount()
    {
        var controller = CreateController(elevatorCount: 5, minFloor: 0, maxFloor: 4);

        Assert.Equal(5, controller.GetSystemState().Elevators.Count);
    }

    [Fact]
    public void GetSystemState_IncludesGlobalPerPersonTimings()
    {
        var controller = CreateController(elevatorCount: 1, elevatorCapacity: 2);
        Assert.True(controller.HandlePersonRequest(0, 2));

        controller.Step();
        var inFlightState = controller.GetSystemState();
        var inFlightPerson = Assert.Single(inFlightState.People);
        Assert.Equal(1, inFlightPerson.WaitSteps);
        Assert.Equal(0, inFlightPerson.RideSteps);

        controller.Step();
        controller.Step();
        controller.Step();
        controller.Step();

        var arrivedState = controller.GetSystemState();
        var arrivedPerson = Assert.Single(arrivedState.People);
        Assert.Equal(PersonState.Arrived, arrivedPerson.State);
        Assert.Equal(1, arrivedPerson.WaitSteps);
        Assert.Equal(4, arrivedPerson.RideSteps);
        Assert.Equal(5, arrivedPerson.TotalSteps);
    }

    [Fact]
    public void Step_TracksEnergyConsumed_WhenElevatorMoves()
    {
        var energyModel = new LinearEnergyModel(baseMoveEnergy: 1m, energyPerAdditionalCapacityUnit: 0m);
        var controller = CreateController(elevatorCount: 1, elevatorCapacity: 2, energyModel: energyModel);
        Assert.True(controller.HandlePersonRequest(2, 4));

        controller.Step();
        controller.Step();

        var state = controller.GetSystemState();
        Assert.Equal(2m, state.TotalEnergyConsumed);
        Assert.Equal(2m, state.Elevators.Single().EnergyConsumed);
    }

    [Fact]
    public void HigherCapacity_ConsumesMoreEnergyPerMove()
    {
        var energyModel = new LinearEnergyModel(baseMoveEnergy: 1m, energyPerAdditionalCapacityUnit: 1.5m);
        var lowCapacityController = CreateController(elevatorCount: 1, elevatorCapacity: 1, energyModel: energyModel);
        var highCapacityController = CreateController(elevatorCount: 1, elevatorCapacity: 3, energyModel: energyModel);

        Assert.True(lowCapacityController.HandlePersonRequest(2, 4));
        Assert.True(highCapacityController.HandlePersonRequest(2, 4));

        lowCapacityController.Step();
        highCapacityController.Step();

        var lowEnergy = lowCapacityController.GetSystemState().TotalEnergyConsumed;
        var highEnergy = highCapacityController.GetSystemState().TotalEnergyConsumed;
        Assert.Equal(1m, lowEnergy);
        Assert.Equal(4m, highEnergy);
        Assert.True(highEnergy > lowEnergy);
    }

    [Fact]
    public void Step_UsesRoutingSelectorPerElevator()
    {
        var strategyByElevator = new Dictionary<int, CountingRoutingStrategy>
        {
            [0] = new CountingRoutingStrategy(),
            [1] = new CountingRoutingStrategy()
        };

        var controller = new ElevatorController(
            new NearestElevatorScheduler(),
            elevatorId => strategyByElevator[elevatorId],
            elevatorCount: 2,
            elevatorCapacity: 2,
            minFloor: 0,
            maxFloor: 4);

        controller.Step();

        Assert.Equal(1, strategyByElevator[0].StepCallCount);
        Assert.Equal(1, strategyByElevator[1].StepCallCount);
    }

    private static ElevatorController CreateController(
        int elevatorCount = 3,
        int elevatorCapacity = Elevator.DefaultCapacity,
        IElevatorEnergyModel? energyModel = null,
        int minFloor = ElevatorController.DefaultMinFloor,
        int maxFloor = ElevatorController.DefaultMaxFloor)
        => new(
            new NearestElevatorScheduler(),
            new NearestStopRoutingStrategy(),
            energyModel: energyModel,
            elevatorCount: elevatorCount,
            elevatorCapacity: elevatorCapacity,
            minFloor: minFloor,
            maxFloor: maxFloor);

    private sealed class CountingRoutingStrategy : IElevatorRoutingStrategy
    {
        public int StepCallCount { get; private set; }

        public void Step(Elevator elevator)
            => StepCallCount++;
    }
}
