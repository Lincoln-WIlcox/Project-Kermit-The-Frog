namespace ProjectKermitTheFrog;

public class RoomFactory
{
    private readonly IRoomNotifier _roomNotifier;

    public RoomFactory(IRoomNotifier roomNotifier)
    {
        _roomNotifier = roomNotifier;
    }

    public Room CreateRoom(string Name)
    {
        return new Room(_roomNotifier) { Name = Name };
    }
}
