using ElevatorSimulation.Application.Controllers;
using ElevatorSimulation.Domain.Energy;
using ElevatorSimulation.Domain.Entities;

namespace ElevatorSimulation.Api.Simulation;

public readonly record struct SimulationConfiguration(
    int ElevatorCount,
    int ElevatorCapacity,
    int MinFloor,
    int MaxFloor,
    decimal BaseMoveEnergy,
    decimal EnergyPerAdditionalCapacityUnit)
{
    public static SimulationConfiguration Default => new(
        ElevatorCount: ElevatorController.DefaultElevatorCount,
        ElevatorCapacity: Elevator.DefaultCapacity,
        MinFloor: ElevatorController.DefaultMinFloor,
        MaxFloor: ElevatorController.DefaultMaxFloor,
        BaseMoveEnergy: LinearEnergyModel.DefaultBaseMoveEnergy,
        EnergyPerAdditionalCapacityUnit: LinearEnergyModel.DefaultEnergyPerAdditionalCapacityUnit);
}
