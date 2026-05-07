using ElevatorSimulation.Application.Controllers;
using ElevatorSimulation.Application.Services;
using ElevatorSimulation.Domain.Energy;
using ElevatorSimulation.Domain.Entities;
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
    public void HandlePersonRequest_ReturnsFalse_ForInvalidTrip()
    {
        var controller = CreateController(elevatorCount: 1, elevatorCapacity: 2);

        Assert.False(controller.HandlePersonRequest(10, 2));
        Assert.False(controller.HandlePersonRequest(2, 10));
        Assert.False(controller.HandlePersonRequest(3, 3));
    }

    [Fact]
    public void Constructor_Throws_WhenElevatorCountExceedsFloorCount()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            CreateController(elevatorCount: 6, minFloor: 0, maxFloor: 4));

        Assert.Equal("elevatorCount", exception.ParamName);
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
            new SstfRoutingStrategy(),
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
