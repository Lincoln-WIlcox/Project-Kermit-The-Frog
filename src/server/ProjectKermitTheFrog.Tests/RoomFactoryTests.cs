using NSubstitute;

namespace ProjectKermitTheFrog.Tests;

public class RoomFactoryTests
{
    const string RoomName = "TestRoomName";

    private readonly IRoomNotifier _roomNotifier;
    private readonly RoomFactory _roomFactory;

    public RoomFactoryTests()
    {
        _roomNotifier = Substitute.For<IRoomNotifier>();
        _roomFactory = new RoomFactory(_roomNotifier);
    }

    [Fact]
    public void CreateRoom_CreatesRoom()
    {
        IRoom room = _roomFactory.CreateRoom(RoomName);
        Assert.NotNull(room);
    }

    [Fact]
    public void CreateRoom_PassedName_HasName()
    {
        IRoom room = _roomFactory.CreateRoom(RoomName);

        Assert.Equal(RoomName, room.Name);
    }

    [Fact]
    public void CreateRoom_MultipleTimes_MakesMultipleRooms()
    {
        IRoom room1 = _roomFactory.CreateRoom(RoomName + "1");
        IRoom room2 = _roomFactory.CreateRoom(RoomName + "2");

        Assert.NotSame(room1, room2);
    }
}
