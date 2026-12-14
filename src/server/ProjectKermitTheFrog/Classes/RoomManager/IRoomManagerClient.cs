namespace ProjectKermitTheFrog;

public interface IRoomManagerClient
{
    Task AddRoomListing(string roomName);
    Task RemoveRoomListing(string roomName);
    Task SetRoomList(IReadOnlyCollection<string> roomNames);
}
