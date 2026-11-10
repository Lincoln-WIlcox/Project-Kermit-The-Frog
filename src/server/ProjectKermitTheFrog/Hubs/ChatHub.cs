using Microsoft.AspNetCore.SignalR;

namespace ProjectKermitTheFrog.Hubs;

public class ChatHub : Hub<IGameClient>
{
    private readonly RoomManager _roomManager;

    public ChatHub(RoomManager roomManager)
    {
        _roomManager = roomManager;
    }

    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();

        await _roomManager.SetRoomList(Context.ConnectionId);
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
        await room.AddMessage(chatMessage);
    }

    public async Task AddRoom(string roomName)
    {
        if (_roomManager.RoomNameInUse(roomName))
            return;

        _roomManager.CreateRoom(roomName);
    }

    public async Task ConnectPlayer(string roomName, string playerName)
    {
        Room? room = _roomManager.GetRoomByName(roomName);

        if (room == null || room.HasPlayerWithName(playerName))
            return;

        Player newPlayer = new Player { Name = playerName, ConnectionId = Context.ConnectionId };
        room.AddPlayer(newPlayer);
        Context.Items["Player"] = newPlayer;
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

        room.RemovePlayer(player);
    }

    private Player? GetContextPlayer()
    {
        return Context.Items["Player"] as Player;
    }
}
