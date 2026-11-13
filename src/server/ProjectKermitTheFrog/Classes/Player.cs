namespace ProjectKermitTheFrog;

public interface IPlayer
{
    string Name { get; set; }
    string ConnectionId { get; set; }
}

public class Player : IPlayer
{
    public string Name { get; set; }
    public string ConnectionId { get; set; }

    public Player(string name, string connectionId)
    {
        Name = name;
        ConnectionId = connectionId;
    }
}
