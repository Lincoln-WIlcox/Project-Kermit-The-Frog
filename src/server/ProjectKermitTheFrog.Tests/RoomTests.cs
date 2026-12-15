using NSubstitute;

namespace ProjectKermitTheFrog.Tests;

public class RoomTests
{
    private readonly IRoomNotifier _roomNotifier;
    private readonly Room _room;

    public RoomTests()
    {
        _roomNotifier = Substitute.For<IRoomNotifier>();
        _room = new Room(_roomNotifier);
    }

    [Fact]
    public async Task AddPlayer_SetsMessageHistoryOfPlayer()
    {
        IPlayer player = Substitute.For<IPlayer>();
        player.Connected.Returns(true);

        await _room.AddPlayer(player);

        await _roomNotifier
            .Received(1)
            .SetMessageHistory(_room.GetMessageHistory(), player.ConnectionId);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(100)]
    public async Task AddingMessage_SendsMessageToPlayers(int playerCount)
    {
        IReadOnlyCollection<IPlayer> players = await Utils.CreateAndAddPlayersToRoom(
            playerCount,
            _room
        );
        IReadOnlyCollection<string> connectionIds = players.Select(p => p.ConnectionId).ToList();

        IPlayer player = Substitute.For<IPlayer>();
        ChatMessage chatMessage = new ChatMessage(player, "Message");
        await _room.AddMessage(chatMessage);

        await _roomNotifier
            .Received(1)
            .SendMessage(
                chatMessage.Player.Name,
                chatMessage.Message,
                Arg.Is<IReadOnlyCollection<string>>(c => c.SequenceEqual(connectionIds))
            );
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 1)]
    [InlineData(1, 2)]
    [InlineData(2, 2)]
    public async Task RemovePlayer_RemovedLastPlayer_InvokesRoomEmpty(
        int playerCount,
        int removalCount
    )
    {
        int invocationCount = 0;
        _room.RoomEmpty += _ => invocationCount++;

        for (int i = 0; i < removalCount; i++)
        {
            IReadOnlyCollection<IPlayer> players = await Utils.CreateAndAddPlayersToRoom(
                playerCount,
                _room
            );

            foreach (IPlayer player in players)
            {
                _room.RemovePlayer(player);
            }
        }

        Assert.True(invocationCount == removalCount);
    }

    [Fact]
    public void AddPlayer_AddingSamePlayerMultipleTimes_OnlyAddsPlayerOnce()
    {
        const int AddTimes = 5;

        CancellationTokenSource cts = new CancellationTokenSource();
        CancellationToken cancellationToken = cts.Token;

        IPlayer player = new Player("name", "connectionId", cancellationToken);

        for (int i = 0; i < AddTimes; i++)
        {
            _room.AddPlayer(player);
        }

        Assert.Same(Assert.Single(_room.GetPlayers()), player);
    }

    [Fact]
    public void PlayerRejoins_SendsMessageHistoryAndCount()
    {
        IPlayer player = Substitute.For<IPlayer>();
        string connectionId = "cid";
        player.ConnectionId.Returns(connectionId);

        player.Connected.Returns(false);

        _room.AddPlayer(player);

        player.PlayerConnected += Raise.Event<Action<IPlayer>>(player);
        player.PlayerDisconnected += Raise.Event<Action<IPlayer>>(player);
        player.PlayerConnected += Raise.Event<Action<IPlayer>>(player);

        _roomNotifier
            .Received(2)
            .SetMessageHistory(Arg.Any<IReadOnlyCollection<ChatMessage>>(), connectionId);

        _roomNotifier.Received(2).SetMessagesSentCount(Arg.Any<int>(), connectionId);
    }
}
