namespace ProjectKermitTheFrog;

public interface IRoomFactory
{
    public IRoom CreateRoom(string Name);
}

public class RoomFactory : IRoomFactory
{
    private readonly IRoomNotifier _roomNotifier;

    public RoomFactory(IRoomNotifier roomNotifier)
    {
        _roomNotifier = roomNotifier;
    }

    public IRoom CreateRoom(string Name)
    {
        return new Room(_roomNotifier) { Name = Name };
    }
}
