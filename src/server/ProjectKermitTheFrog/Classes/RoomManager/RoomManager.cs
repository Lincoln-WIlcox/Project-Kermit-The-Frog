namespace ProjectKermitTheFrog;

public interface IRoomManager
{
    IRoom? GetRoomWithPlayer(IPlayer player);

    IRoom? GetRoomByName(string roomName);

    bool RoomNameInUse(string roomName);

    Task<IRoom?> CreateRoom(string roomName);

    Task AddRoom(IRoom room);

    Task RemoveRoom(IRoom room);

    Task SetRoomList(string connectionId);
}

public class RoomManager : IRoomManager
{
    public const int RoomExpirationMinutes = 10;

    private readonly IRoomManagerNotifier _roomManagerNotifier;
    private readonly IRoomFactory _roomFactory;
    private readonly TimeProvider _timeProvider;

    private List<IRoom> Rooms { get; set; } = [];
    private Dictionary<IRoom, CancellationTokenSource> RoomsQueuedForExpiration = [];

    public RoomManager(
        IRoomManagerNotifier roomManagerNotifier,
        IRoomFactory roomFactory,
        TimeProvider timeProvider
    )
    {
        _roomManagerNotifier = roomManagerNotifier;
        _roomFactory = roomFactory;
        _timeProvider = timeProvider;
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

    public async Task<IRoom?> CreateRoom(string roomName)
    {
        if (RoomNameInUse(roomName))
            return null;

        IRoom newRoom = _roomFactory.CreateRoom(roomName);
        await AddRoom(newRoom);
        return newRoom;
    }

    public bool HasRoom(IRoom room)
    {
        return Rooms.Contains(room);
    }

    public Task AddRoom(IRoom room)
    {
        Rooms.Add(room);
        room.RoomEmpty += OnRoomBecomeEmpty;
        room.PlayerJoined += OnPlayerJoinRoom;

        if (!room.HasPlayers())
        {
            QueueRoomExpiration(room);
        }

        return _roomManagerNotifier.SendRoomCreated(room.Name);
    }

    public Task RemoveRoom(IRoom room)
    {
        if (!HasRoom(room))
            return Task.CompletedTask;

        if (RoomsQueuedForExpiration.ContainsKey(room))
            UnqueueRoomExpiration(room);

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

        if (RoomsQueuedForExpiration.ContainsKey(joinedRoom))
            UnqueueRoomExpiration(joinedRoom);
    }

    private void OnRoomBecomeEmpty(IRoom room)
    {
        CancellationTokenSource tokenSource = QueueRoomExpiration(room);
        RoomsQueuedForExpiration[room] = tokenSource;
    }

    private CancellationTokenSource QueueRoomExpiration(IRoom room)
    {
        CancellationTokenSource cancellationTokenSource = new();

        _ = ExpireRoomAfterDelay(room, cancellationTokenSource.Token);

        return cancellationTokenSource;
    }

    private void UnqueueRoomExpiration(IRoom room)
    {
        RoomsQueuedForExpiration[room].Cancel();
        RoomsQueuedForExpiration[room].Dispose();
        RoomsQueuedForExpiration.Remove(room);
    }

    private async Task ExpireRoomAfterDelay(IRoom room, CancellationToken token)
    {
        try
        {
            await Task.Delay(GetRoomExpirationTimeSpan(), _timeProvider, token);
            await RemoveRoom(room);
        }
        catch (OperationCanceledException) { }
    }

    public static TimeSpan GetRoomExpirationTimeSpan()
    {
        return TimeSpan.FromMinutes(RoomExpirationMinutes);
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
