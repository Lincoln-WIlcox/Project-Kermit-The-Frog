using Microsoft.VisualStudio.TestPlatform.Utilities;
using NSubstitute;
using NSubstitute.Extensions;
using NSubstitute.ReturnsExtensions;
using ProjectKermitTheFrog;

namespace ProjectKermitTheFrog.Tests;

public class RoomManagerTests
{
    private readonly RoomManager _roomManager;

    public RoomManagerTests()
    {
        IRoomManagerNotifier rmn = Substitute.For<IRoomManagerNotifier>();
        IRoomFactory rf = Substitute.For<IRoomFactory>();
        _roomManager = new RoomManager(rmn, rf);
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
        Assert.Throws<RoomManager.PlayerInMultipleRoomsException>(
            () => room2.PlayerJoined += Raise.Event<Action<IRoom, IPlayer>>(room2, player)
        );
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
