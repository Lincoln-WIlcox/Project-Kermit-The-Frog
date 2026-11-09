using Microsoft.AspNetCore.SignalR;

namespace ProjectKermitTheFrog.Hubs;

public class ChatHub : Hub
{
    private readonly RoomManager _roomManager;

    public ChatHub(RoomManager roomManager)
    {
        _roomManager = roomManager;
    }

    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();

        List<string> roomNames = _roomManager.Rooms.Select(r => r.Name).ToList();
        await Clients.Caller.SendAsync("SetRoomList", roomNames);
    }

    public async Task SendMessage(string message)
    {
        Player? player = GetContextPlayer();

        if (player == null)
            return;

        Room? room = _roomManager.GetRoomWithPlayer(player);

        if (room == null)
            return;

        ChatMessage chatMessage = new ChatMessage { Author = player, Message = message };
        room.AddMessage(chatMessage);
        await Clients.Group(room.Name).SendAsync("ReceiveMessage", player.Name, message);
    }

    public async Task AddRoom(string roomName)
    {
        if (_roomManager.RoomNameInUse(roomName))
            return;

        Room newRoom = new Room { Players = [], Name = roomName };
        _roomManager.Rooms.Add(newRoom);
        await Clients.All.SendAsync("AddRoomListing", newRoom.Name);
    }

    public async Task ConnectPlayer(string roomName, string playerName)
    {
        Room? room = _roomManager.GetRoomByName(roomName);

        if (room == null || room.HasPlayerWithName(playerName))
            return;

        Player newPlayer = new Player { Name = playerName, ConnectionId = Context.ConnectionId };
        room.Players.Add(newPlayer);
        Context.Items["Player"] = newPlayer;

        List<List<string>> messageHistory = room
            .ChatHistory.Select(cm => new List<string> { cm.Author.Name, cm.Message })
            .ToList();
        await Clients.Caller.SendAsync("SetMessageHistory", messageHistory);

        await Groups.AddToGroupAsync(Context.ConnectionId, room.Name);
    }

    public async Task DisconnectPlayer()
    {
        await RemovePlayer();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await RemovePlayer();

        await base.OnDisconnectedAsync(exception);
    }

    private async Task RemovePlayer()
    {
        Player? player = GetContextPlayer();

        if (player == null)
            return;

        Context.Items["Player"] = null;
        Room? room = _roomManager.GetRoomWithPlayer(player);

        if (room == null)
            return;

        await Groups.RemoveFromGroupAsync(Context.ConnectionId, room.Name);
        room.Players.Remove(player);

        if (room.Players.Count == 0)
        {
            _roomManager.Rooms.Remove(room);
            await Clients.All.SendAsync("RemoveRoomListing", room.Name);
        }
    }

    private Player? GetContextPlayer()
    {
        return Context.Items["Player"] as Player;
    }
}
