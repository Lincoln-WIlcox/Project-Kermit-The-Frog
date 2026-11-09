namespace ProjectKermitTheFrog;

public class RoomManager
{
    public List<Room> Rooms { get; set; }

    public RoomManager()
    {
        Rooms = new List<Room> { };
    }

    public Room? GetRoomWithPlayer(Player player)
    {
        foreach (Room room in Rooms)
        {
            if (room.Players.Contains(player))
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
}
