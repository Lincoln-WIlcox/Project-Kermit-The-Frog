using Microsoft.AspNetCore.SignalR;
using ProjectKermitTheFrog.Hubs;

namespace ProjectKermitTheFrog;

public interface IRoomManagerNotifier
{
    Task SendRoomCreated(string roomName);
    Task SendRoomRemoved(string roomName);
    Task SendRoomList(IReadOnlyCollection<string> roomNames, string connectionId);
}

public class RoomManagerNotifier<THub, TClient> : IRoomManagerNotifier
    where THub : Hub<TClient>
    where TClient : class, IRoomManagerClient
{
    private readonly IHubContext<THub, TClient> _hubContext;

    public RoomManagerNotifier(IHubContext<THub, TClient> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task SendRoomCreated(string roomName)
    {
        return _hubContext.Clients.All.AddRoomListing(roomName);
    }

    public Task SendRoomRemoved(string roomName)
    {
        return _hubContext.Clients.All.RemoveRoomListing(roomName);
    }

    public Task SendRoomList(IReadOnlyCollection<string> roomNames, string connectionId)
    {
        return _hubContext.Clients.Client(connectionId).SetRoomList(roomNames);
    }
}
