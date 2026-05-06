using ElevatorSimulation.Api.Simulation;

namespace ElevatorSimulation.Api.Contracts;

public sealed record ConfigureSimulationRequest(
    int ElevatorCount,
    int ElevatorCapacity,
    int MinFloor,
    int MaxFloor,
    decimal BaseMoveEnergy,
    decimal EnergyPerAdditionalCapacityUnit)
{
    public SimulationConfiguration ToConfiguration()
        => new(
            ElevatorCount,
            ElevatorCapacity,
            MinFloor,
            MaxFloor,
            BaseMoveEnergy,
            EnergyPerAdditionalCapacityUnit);
}
