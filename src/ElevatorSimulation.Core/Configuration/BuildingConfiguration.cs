namespace ElevatorSimulation.Core.Configuration;

public sealed class BuildingConfiguration
{
    public BuildingConfiguration(int elevatorCount = 3, int minFloor = 0, int maxFloor = 9)
    {
        if (elevatorCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(elevatorCount), "Elevator count must be greater than zero.");
        }

        if (minFloor >= maxFloor)
        {
            throw new ArgumentException("minFloor must be less than maxFloor.");
        }

        ElevatorCount = elevatorCount;
        MinFloor = minFloor;
        MaxFloor = maxFloor;
    }

    public int ElevatorCount { get; }

    public int MinFloor { get; }

    public int MaxFloor { get; }

    public bool IsValidFloor(int floor)
    {
        return floor >= MinFloor && floor <= MaxFloor;
    }
}
