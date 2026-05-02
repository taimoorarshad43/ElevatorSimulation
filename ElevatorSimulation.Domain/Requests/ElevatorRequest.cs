namespace ElevatorSimulation.Domain.Requests;

public abstract class ElevatorRequest
{
    public int Floor { get; }

    protected ElevatorRequest(int floor)
    {
        Floor = floor;
    }
}