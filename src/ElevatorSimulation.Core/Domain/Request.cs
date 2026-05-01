namespace ElevatorSimulation.Core.Domain;

public readonly record struct Request(int Floor, RequestType Type)
{
    public bool IsPickup()
    {
        return Type is RequestType.PickupUp or RequestType.PickupDown;
    }
}
