namespace ProjectKermitTheFrog;

public interface IRoomManagerNotifier
{
    Task SendRoomCreated(string roomName);
    Task SendRoomRemoved(string roomName);
    Task SendRoomList(IReadOnlyCollection<string> roomNames, string connectionId);
}
