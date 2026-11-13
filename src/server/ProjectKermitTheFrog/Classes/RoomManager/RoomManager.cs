namespace ProjectKermitTheFrog;

public interface IRoomManager
{
    IRoom? GetRoomWithPlayer(IPlayer player);

    IRoom? GetRoomByName(string roomName);

    bool RoomNameInUse(string roomName);

    Task<IRoom> CreateRoom(string roomName);

    Task AddRoom(IRoom room);

    Task RemoveRoom(IRoom room);

    Task SetRoomList(string connectionId);
}

public class RoomManager
{
    private readonly IRoomManagerNotifier _roomManagerNotifier;
    private readonly IRoomFactory _roomFactory;

    private List<IRoom> Rooms { get; set; } = [];

    public RoomManager(IRoomManagerNotifier roomManagerNotifier, IRoomFactory roomFactory)
    {
        _roomManagerNotifier = roomManagerNotifier;
        _roomFactory = roomFactory;
    }

    public IRoom? GetRoomWithPlayer(IPlayer player)
    {
        foreach (IRoom room in Rooms)
        {
            if (room.HasPlayer(player))
            {
                return room;
            }
        }

        return null;
    }

    public IRoom? GetRoomByName(string roomName)
    {
        return Rooms.FirstOrDefault(room => room.Name == roomName);
    }

    public bool RoomNameInUse(string roomName)
    {
        return Rooms.Any(room => room.Name == roomName);
    }

    public async Task<IRoom> CreateRoom(string roomName)
    {
        IRoom newRoom = _roomFactory.CreateRoom(roomName);
        await AddRoom(newRoom);
        return newRoom;
    }

    public Task AddRoom(IRoom room)
    {
        Rooms.Add(room);
        room.RoomEmpty += OnRoomBecomeEmpty;
        room.PlayerJoined += OnPlayerJoinRoom;
        return _roomManagerNotifier.SendRoomCreated(room.Name);
    }

    public Task RemoveRoom(IRoom room)
    {
        Rooms.Remove(room);
        room.RoomEmpty -= OnRoomBecomeEmpty;
        return _roomManagerNotifier.SendRoomRemoved(room.Name);
    }

    public Task SetRoomList(string connectionId)
    {
        return _roomManagerNotifier.SendRoomList(Rooms.Select(r => r.Name).ToArray(), connectionId);
    }

    private void OnPlayerJoinRoom(IRoom joinedRoom, IPlayer player)
    {
        foreach (IRoom room in Rooms)
        {
            if (room == joinedRoom)
                continue;

            if (room.HasPlayer(player))
                throw new PlayerInMultipleRoomsException(
                    $"Attempted to add player {player.Name} to room {joinedRoom.Name} while player was already in room {room.Name}."
                );
        }
    }

    private async void OnRoomBecomeEmpty(IRoom room)
    {
        await RemoveRoom(room);
    }

    public class PlayerInMultipleRoomsException : Exception
    {
        public PlayerInMultipleRoomsException() { }

        public PlayerInMultipleRoomsException(string message)
            : base(message) { }

        public PlayerInMultipleRoomsException(string message, Exception inner)
            : base(message, inner) { }
    }
}
