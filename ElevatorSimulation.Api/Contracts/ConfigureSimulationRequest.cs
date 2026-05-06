using ElevatorSimulation.Api.Simulation;
using ElevatorSimulation.Domain.Enums;

namespace ElevatorSimulation.Api.Contracts;

public sealed record ConfigureSimulationRequest(
    int ElevatorCount,
    int ElevatorCapacity,
    int MinFloor,
    int MaxFloor,
    decimal BaseMoveEnergy,
    decimal EnergyPerAdditionalCapacityUnit,
    IReadOnlyList<RoutingStrategyType>? ElevatorStrategies)
{
    public SimulationConfiguration ToConfiguration()
        => new(
            ElevatorCount,
            ElevatorCapacity,
            MinFloor,
            MaxFloor,
            BaseMoveEnergy,
            EnergyPerAdditionalCapacityUnit,
            ElevatorStrategies);
}
