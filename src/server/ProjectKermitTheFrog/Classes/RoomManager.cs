using Microsoft.AspNetCore.SignalR;

namespace ProjectKermitTheFrog;

public class RoomManager
{
    private readonly IRoomManagerNotifier _roomManagerNotifier;
    private readonly RoomFactory _roomFactory;

    private List<Room> Rooms { get; set; } = [];

    public RoomManager(IRoomManagerNotifier roomManagerNotifier, RoomFactory roomFactory)
    {
        _roomManagerNotifier = roomManagerNotifier;
        _roomFactory = roomFactory;
    }

    public Room? GetRoomWithPlayer(Player player)
    {
        foreach (Room room in Rooms)
        {
            if (room.HasPlayer(player))
            {
                return room;
            }
        }

        return null;
    }

    public Room? GetRoomByName(string roomName)
    {
        return Rooms.FirstOrDefault(room => room.Name == roomName);
    }

    public bool RoomNameInUse(string roomName)
    {
        return Rooms.Any(room => room.Name == roomName);
    }

    public async Task<Room> CreateRoom(string roomName)
    {
        Room newRoom = _roomFactory.CreateRoom(roomName);
        await AddRoom(newRoom);
        return newRoom;
    }

    public Task AddRoom(Room room)
    {
        Rooms.Add(room);
        room.roomEmpty += OnRoomBecomeEmpty;
        return _roomManagerNotifier.SendRoomCreated(room.Name);
    }

    public Task RemoveRoom(Room room)
    {
        Rooms.Remove(room);
        room.roomEmpty -= OnRoomBecomeEmpty;
        return _roomManagerNotifier.SendRoomRemoved(room.Name);
    }

    public Task SetRoomList(string connectionId)
    {
        return _roomManagerNotifier.SendRoomList(Rooms.Select(r => r.Name).ToArray(), connectionId);
    }

    private async void OnRoomBecomeEmpty(Room room)
    {
        await RemoveRoom(room);
    }
}
