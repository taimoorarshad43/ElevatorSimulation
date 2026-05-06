using ElevatorSimulation.Application.Controllers;
using ElevatorSimulation.Application.Models;
using ElevatorSimulation.Application.Services;
using ElevatorSimulation.Domain.Energy;
using ElevatorSimulation.Domain.Routing;

namespace ElevatorSimulation.Api.Simulation;

public sealed class SimulationHost
{
    private readonly object _syncRoot = new();

    private ElevatorController _controller;
    private SimulationConfiguration _configuration;

    public SimulationHost()
    {
        _configuration = SimulationConfiguration.Default;
        _controller = BuildController(_configuration);
    }

    public SimulationConfiguration GetConfiguration()
    {
        lock (_syncRoot)
        {
            return _configuration;
        }
    }

    public SystemStateSnapshot GetState()
    {
        lock (_syncRoot)
        {
            return _controller.GetSystemState();
        }
    }

    public SystemStateSnapshot Configure(SimulationConfiguration configuration)
    {
        lock (_syncRoot)
        {
            _configuration = configuration;
            _controller = BuildController(_configuration);
            return _controller.GetSystemState();
        }
    }

    public SystemStateSnapshot Reset()
    {
        lock (_syncRoot)
        {
            _controller = BuildController(_configuration);
            return _controller.GetSystemState();
        }
    }

    public (bool Accepted, SystemStateSnapshot State) AddPerson(int startFloor, int destinationFloor)
    {
        lock (_syncRoot)
        {
            var accepted = _controller.HandlePersonRequest(startFloor, destinationFloor);
            return (accepted, _controller.GetSystemState());
        }
    }

    public SystemStateSnapshot Step(int count)
    {
        lock (_syncRoot)
        {
            for (var i = 0; i < count; i++)
            {
                _controller.Step();
            }

            return _controller.GetSystemState();
        }
    }

    private static ElevatorController BuildController(SimulationConfiguration configuration)
    {
        var energyModel = new LinearEnergyModel(
            configuration.BaseMoveEnergy,
            configuration.EnergyPerAdditionalCapacityUnit);

        if (configuration.ElevatorStrategies is { Count: > 0 } strategies)
        {
            if (strategies.Count != configuration.ElevatorCount)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(configuration),
                    "If provided, elevatorStrategies length must match elevatorCount.");
            }

            return new ElevatorController(
                new NearestElevatorScheduler(),
                elevatorId => RoutingStrategyFactory.Create(strategies[elevatorId]),
                energyModel: energyModel,
                elevatorCount: configuration.ElevatorCount,
                elevatorCapacity: configuration.ElevatorCapacity,
                minFloor: configuration.MinFloor,
                maxFloor: configuration.MaxFloor);
        }

        return new ElevatorController(
            new NearestElevatorScheduler(),
            new LookRoutingStrategy(),
            energyModel: energyModel,
            elevatorCount: configuration.ElevatorCount,
            elevatorCapacity: configuration.ElevatorCapacity,
            minFloor: configuration.MinFloor,
            maxFloor: configuration.MaxFloor);
    }
}
