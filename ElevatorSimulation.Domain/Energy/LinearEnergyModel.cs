using ElevatorSimulation.Domain.Interfaces;

namespace ElevatorSimulation.Domain.Energy;

public sealed class LinearEnergyModel : IElevatorEnergyModel
{
    public const decimal DefaultBaseMoveEnergy = 1m;
    public const decimal DefaultEnergyPerAdditionalCapacityUnit = 1.5m;

    private readonly decimal _baseMoveEnergy;
    private readonly decimal _energyPerAdditionalCapacityUnit;

    public LinearEnergyModel(
        decimal baseMoveEnergy = DefaultBaseMoveEnergy,
        decimal energyPerAdditionalCapacityUnit = DefaultEnergyPerAdditionalCapacityUnit)
    {
        if (baseMoveEnergy < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(baseMoveEnergy), "Base move energy must be zero or greater.");
        }

        if (energyPerAdditionalCapacityUnit < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(energyPerAdditionalCapacityUnit), "Energy per additional capacity unit must be zero or greater.");
        }

        _baseMoveEnergy = baseMoveEnergy;
        _energyPerAdditionalCapacityUnit = energyPerAdditionalCapacityUnit;
    }

    public decimal GetMoveEnergyCost(int elevatorCapacity)
    {
        if (elevatorCapacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(elevatorCapacity), "Elevator capacity must be greater than zero.");
        }

        var additionalCapacityUnits = elevatorCapacity - 1;
        return _baseMoveEnergy + (additionalCapacityUnits * _energyPerAdditionalCapacityUnit);
    }
}
