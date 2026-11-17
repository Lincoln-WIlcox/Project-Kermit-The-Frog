using Microsoft.AspNetCore.SignalR;
using NSubstitute;
using ProjectKermitTheFrog;
using ProjectKermitTheFrog.Hubs;

public class ChatHubTests
{
    private readonly ChatHub _chatHub;
    private readonly IRoomManager _roomManager;
    private readonly IHubCallerClients<IGameClient> _clients;
    private readonly HubCallerContext _context;

    public ChatHubTests()
    {
        _roomManager = Substitute.For<IRoomManager>();
        _clients = Substitute.For<IHubCallerClients<IGameClient>>();
        _context = Substitute.For<HubCallerContext>();
        _chatHub = new ChatHub(_roomManager) { Clients = _clients, Context = _context };
    }

    [Fact]
    public async Task SendMessage_HasPlayerAndRoom_AddsMessage()
    {
        const string playerName = "my cool name";
        const string message = "my cool message";
        IPlayer player = AddContextPlayer();
        player.Name.Returns(playerName);
        IRoom room = Substitute.For<IRoom>();

        _roomManager.GetRoomWithPlayer(player).Returns(room);

        await _chatHub.SendMessage(message);
        await room.Received()
            .AddMessage(
                Arg.Is<ChatMessage>(cm => cm.Player.Name == player.Name && cm.Message == message)
            );
    }

    [Fact]
    public async Task SendMessage_NoContextPlayer_NoThrow()
    {
        _context.Items[ChatHub.PlayerContextIndex].Returns(null);

        //a throw causes the test to fail without an assertion
        Exception ex = await Record.ExceptionAsync(() => _chatHub.SendMessage("my epic message"));

        Assert.Null(ex);
    }

    [Fact]
    public async Task SendMessage_NoRoomWithPlayer_NoThrow()
    {
        IPlayer player = AddContextPlayer();

        _roomManager.GetRoomWithPlayer(player).Returns(null as IRoom);
        Exception ex = await Record.ExceptionAsync(() => _chatHub.SendMessage("my epic message"));

        Assert.Null(ex);
    }

    [Fact]
    public async Task ConnectPlayer_ConnectsPlayer()
    {
        const string roomName = "my cool room name";
        const string playerName = "my cool player name";
        IRoom room = Substitute.For<IRoom>();

        room.GetPlayerWithName(playerName).Returns(null as IPlayer);
        _roomManager.GetRoomByName(roomName).Returns(room);
        await _chatHub.ConnectPlayer(roomName, playerName);

        await room.Received().AddPlayer(Arg.Is<IPlayer>(p => p.Name == playerName));
    }

    [Fact]
    public async Task ConnectPlayer_NoRoomWithName_NoThrow()
    {
        _roomManager.GetRoomByName(Arg.Any<string>()).Returns(null as IRoom);

        Exception ex = await Record.ExceptionAsync(
            () => _chatHub.ConnectPlayer("my cool room name", "my cool player name")
        );

        Assert.Null(ex);
    }

    [Fact]
    public async void ConnectPlayer_RoomHasPlayerWithName_ReconnectsPlayer()
    {
        const string roomName = "my cool room name";
        const string playerName = "my cool player name";
        const string connectionId = "my cool connection id";

        CancellationToken cancellationToken = new();
        _context.ConnectionId.Returns(connectionId);
        _context.ConnectionAborted.Returns(cancellationToken);

        IPlayer player = Substitute.For<IPlayer>();
        IRoom room = Substitute.For<IRoom>();

        player.Connected.Returns(false);
        _roomManager.GetRoomByName(roomName).Returns(room);
        room.GetPlayerWithName(playerName).Returns(player);
        await _chatHub.ConnectPlayer(roomName, playerName);

        player.Received().ConnectPlayer(connectionId, cancellationToken);
    }

    [Fact]
    public async void ConnectPlayer_PlayerConnectedWithName_NoThrow()
    {
        const string roomName = "my cool room name";
        const string playerName = "my cool player name";
        const string connectionId = "my cool connection id";

        CancellationToken cancellationToken = new();
        _context.ConnectionId.Returns(connectionId);
        _context.ConnectionAborted.Returns(cancellationToken);

        IPlayer player = Substitute.For<IPlayer>();
        IRoom room = Substitute.For<IRoom>();

        player.Connected.Returns(true);
        _roomManager.GetRoomByName(roomName).Returns(room);
        room.GetPlayerWithName(playerName).Returns(player);

        Exception ex = await Record.ExceptionAsync(
            () => _chatHub.ConnectPlayer(roomName, playerName)
        );

        player.DidNotReceive().ConnectPlayer(connectionId, cancellationToken);
        Assert.Null(ex);
    }

    [Fact]
    public async Task DisconnectPlayer_DisconnectsPlayer()
    {
        IPlayer player = AddContextPlayer();

        IRoom room = Substitute.For<IRoom>();
        _roomManager.GetRoomWithPlayer(player).Returns(room);

        await _chatHub.DisconnectPlayer();

        Assert.Null(_context.Items[ChatHub.PlayerContextIndex]);
    }

    [Fact]
    public async Task DisconnectPlayer_NoPlayer_NoThrow()
    {
        Exception ex = await Record.ExceptionAsync(() => _chatHub.DisconnectPlayer());

        Assert.Null(ex);
    }

    [Fact]
    public async Task DisconnectPlayer_PlayerNotInRoom_NoThrow()
    {
        AddContextPlayer();

        Exception ex = await Record.ExceptionAsync(() => _chatHub.DisconnectPlayer());

        Assert.Null(ex);
    }

    private IPlayer AddContextPlayer()
    {
        IPlayer player = Substitute.For<IPlayer>();
        _context.Items[ChatHub.PlayerContextIndex].Returns(player);
        return player;
    }
}
