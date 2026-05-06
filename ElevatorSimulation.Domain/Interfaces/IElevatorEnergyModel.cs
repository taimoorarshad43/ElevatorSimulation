namespace ElevatorSimulation.Domain.Interfaces;

public interface IElevatorEnergyModel
{
    decimal GetMoveEnergyCost(int elevatorCapacity);
}
