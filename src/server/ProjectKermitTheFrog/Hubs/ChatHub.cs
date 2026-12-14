using Microsoft.AspNetCore.SignalR;

namespace ProjectKermitTheFrog.Hubs;

public class ChatHub : Hub<IGameClient>
{
    public const string PlayerContextIndex = "Player";

    private readonly IRoomManager _roomManager;

    public ChatHub(IRoomManager roomManager)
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
        IPlayer? player = GetContextPlayer();

        if (player == null)
            return;

        IRoom? room = _roomManager.GetRoomWithPlayer(player);

        if (room == null)
            return;

        ChatMessage chatMessage = new ChatMessage(player, message);
        await room.AddMessage(chatMessage);
    }

    public async Task AddRoom(string roomName)
    {
        await _roomManager.CreateRoom(roomName);
    }

    public async Task ConnectPlayer(string roomName, string playerName)
    {
        IRoom? room = _roomManager.GetRoomByName(roomName);

        if (room == null)
            return;

        IPlayer? existingPlayer = room.GetPlayerWithName(playerName);
        IPlayer usingPlayer;

        if (existingPlayer != null)
        {
            if (!existingPlayer.Connected)
                existingPlayer.ConnectPlayer(Context.ConnectionId, Context.ConnectionAborted);
            usingPlayer = existingPlayer;
        }
        else
        {
            IPlayer newPlayer = new Player(
                playerName,
                Context.ConnectionId,
                Context.ConnectionAborted
            );
            await room.AddPlayer(newPlayer);
            usingPlayer = newPlayer;
        }

        Context.Items["Player"] = usingPlayer;
    }

    public Task DisconnectPlayer()
    {
        RemovePlayer();
        return Task.CompletedTask;
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        RemovePlayer();

        await base.OnDisconnectedAsync(exception);
    }

    private void RemovePlayer()
    {
        IPlayer? player = GetContextPlayer();

        if (player == null)
            return;

        Context.Items[PlayerContextIndex] = null;

        player.DisconnectPlayer();
        return;
    }

    private IPlayer? GetContextPlayer()
    {
        return Context.Items[PlayerContextIndex] as IPlayer;
    }
}
