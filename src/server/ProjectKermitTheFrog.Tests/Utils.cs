using NSubstitute;

namespace ProjectKermitTheFrog.Tests;

class Utils
{
    public static async Task<IReadOnlyCollection<IPlayer>> CreateAndAddPlayersToRoom(
        int amount,
        IRoom room
    )
    {
        List<IPlayer> players = [];
        for (int i = 0; i < amount; i++)
        {
            IPlayer player = Substitute.For<IPlayer>();
            player.Name.Returns("player " + i);
            player.ConnectionId.Returns("connection id " + i);
            await room.AddPlayer(player);
            players.Add(player);
        }
        return players;
    }
}
