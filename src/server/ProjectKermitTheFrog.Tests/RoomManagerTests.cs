using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace ProjectKermitTheFrog.Tests;

public class RoomManagerTests
{
    private readonly RoomManager _roomManager;
    private readonly IRoomFactory _roomFactory;
    private readonly IRoomManagerNotifier _roomManagerNotifier;
    private readonly FakeTimeProvider _timeProvider;

    public RoomManagerTests()
    {
        _roomManagerNotifier = Substitute.For<IRoomManagerNotifier>();
        _roomFactory = Substitute.For<IRoomFactory>();
        _timeProvider = new FakeTimeProvider();
        _roomManager = new RoomManager(_roomManagerNotifier, _roomFactory, _timeProvider);
    }

    [Fact]
    public async Task GetRoomWithPlayer_ReturnsRoomWithPlayer()
    {
        IReadOnlyCollection<IRoom> rooms = await CreateAndAddRooms(2);
        IRoom room = rooms.First();
        IPlayer player = Substitute.For<IPlayer>();

        room.HasPlayer(player).Returns(true);

        IRoom? foundRoom = _roomManager.GetRoomWithPlayer(player);

        Assert.NotNull(foundRoom);
        Assert.Same(room, foundRoom);
    }

    [Fact]
    public async Task OnRoomPlayerAdded_WhilePlayerInOtherRoom_ThrowError()
    {
        IRoom room1 = (await CreateAndAddRooms(1)).First();
        IRoom room2 = (await CreateAndAddRooms(1)).First();

        IPlayer player = Substitute.For<IPlayer>();

        room1.HasPlayer(player).Returns(true);
        Exception ex = Record.Exception(
            () => room2.PlayerJoined += Raise.Event<Action<IRoom, IPlayer>>(room2, player)
        );

        Assert.IsType<RoomManager.PlayerInMultipleRoomsException>(ex);
    }

    [Fact]
    public async Task CreateRoom_CreatesRoom()
    {
        const string roomName = "my cool room";
        IRoom room = Substitute.For<IRoom>();
        _roomFactory.CreateRoom(roomName).Returns(room);
        IRoom? createdRoom = await _roomManager.CreateRoom(roomName);
        Assert.Same(room, createdRoom);
    }

    [Fact]
    public async Task CreateRoom_RoomNameInUse_DoesNotMakeRoom()
    {
        const string roomName = "my cool room";

        IRoom room = Substitute.For<IRoom>();
        room.Name.Returns(roomName);
        _roomFactory.CreateRoom(roomName).Returns(room);
        await _roomManager.CreateRoom(roomName);
        Assert.Null(await _roomManager.CreateRoom(roomName));
    }

    [Fact]
    public async Task RemoveRoom_RemovesRoom()
    {
        IRoom room = Substitute.For<IRoom>();

        await _roomManager.AddRoom(room);
        await _roomManager.RemoveRoom(room);

        Assert.False(_roomManager.HasRoom(room));
    }

    [Fact]
    public async Task RemoveRoom_RoomNotRegistered_NoNotification()
    {
        IRoom room = Substitute.For<IRoom>();

        await _roomManager.RemoveRoom(room);

        await _roomManagerNotifier.DidNotReceive().SendRoomRemoved(Arg.Any<string>());
    }

    [Fact]
    public async Task AddRoom_NotEmptyForExpireTime_HasRoom()
    {
        IRoom room = Substitute.For<IRoom>();
        room.HasPlayers().Returns(true);

        await _roomManager.AddRoom(room);

        _timeProvider.Advance(RoomManager.GetRoomExpirationTimeSpan());

        Assert.True(_roomManager.HasRoom(room));
    }

    [Fact]
    public async Task AddRoom_NotEmptyForExpireTime_RemovesRoom()
    {
        IRoom room = Substitute.For<IRoom>();
        room.HasPlayers().Returns(false);

        await _roomManager.AddRoom(room);

        _timeProvider.Advance(RoomManager.GetRoomExpirationTimeSpan());

        Assert.False(_roomManager.HasRoom(room));
    }

    [Fact]
    public async Task OnRoomEmpty_EmptyForTime_RemovesRoom()
    {
        IRoom room = Substitute.For<IRoom>();
        room.HasPlayers().Returns(true);

        await _roomManager.AddRoom(room);

        room.HasPlayers().Returns(false);
        room.RoomEmpty += Raise.Event<Action<IRoom>>(room);

        _timeProvider.Advance(RoomManager.GetRoomExpirationTimeSpan());

        Assert.False(_roomManager.HasRoom(room));
    }

    //test name is a little confusing but it means this:
    //if a room is empty but then becomes not empty,
    //after expiration time passes the room should not have been removed.
    //in other words, it's testing that the expiration of an empty room
    //gets cancelled when a player joins the room.
    [Fact]
    public async Task OnRoomBecomeNotEmpty_NotEmptyForTime_DoesNotRemoveRoom()
    {
        IRoom room = Substitute.For<IRoom>();
        room.HasPlayers().Returns(true);

        await _roomManager.AddRoom(room);

        room.HasPlayers().Returns(false);
        room.RoomEmpty += Raise.Event<Action<IRoom>>(room);

        _timeProvider.Advance(TimeSpan.FromMinutes(RoomManager.RoomExpirationMinutes - 1));

        IPlayer player = Substitute.For<IPlayer>();
        room.HasPlayers().Returns(true);
        room.PlayerJoined += Raise.Event<Action<IRoom, IPlayer>>(room, player);

        _timeProvider.Advance(TimeSpan.FromMinutes(RoomManager.RoomExpirationMinutes));

        Assert.True(_roomManager.HasRoom(room));
    }

    private async Task<IReadOnlyCollection<IRoom>> CreateAndAddRooms(int roomCount)
    {
        List<IRoom> rooms = [];
        for (int i = 0; i < roomCount; i++)
        {
            IRoom room = Substitute.For<IRoom>();
            await _roomManager.AddRoom(room);
            rooms.Add(room);
        }
        return rooms;
    }
}
