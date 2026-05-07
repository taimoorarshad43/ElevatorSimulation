namespace ElevatorSimulation.Domain.Interfaces;

// Allows for pluggable energy models
// Right now only linear but we can implement more models later
public interface IElevatorEnergyModel
{
    decimal GetMoveEnergyCost(int elevatorCapacity);
}
