namespace ProjectKermitTheFrog;

public interface IRoom
{
    string Name { get; }

    event Action<IRoom>? RoomEmpty;
    event Action<IRoom, IPlayer>? PlayerJoined;
    Task AddPlayer(IPlayer player);
    void RemovePlayer(IPlayer player);
    bool HasPlayers();
    bool HasPlayer(IPlayer player);
    bool HasPlayerWithName(string playerName);
    Task AddMessage(ChatMessage chatMessage);
    IReadOnlyCollection<IPlayer> GetPlayers();
    IReadOnlyCollection<ChatMessage> GetMessageHistory();
}

public class Room : IRoom
{
    private List<IPlayer> Players { get; set; } = [];
    private List<ChatMessage> ChatHistory { get; set; } = [];
    public string Name { get; set; } = "";
    public event Action<IRoom>? RoomEmpty;
    public event Action<IRoom, IPlayer>? PlayerJoined;

    private readonly IRoomNotifier _roomNotifier;

    public Room(IRoomNotifier roomNotifier)
    {
        _roomNotifier = roomNotifier;
    }

    public Task AddPlayer(IPlayer player)
    {
        if (Players.Contains(player))
            return Task.CompletedTask;
        Players.Add(player);
        PlayerJoined?.Invoke(this, player);
        return _roomNotifier.SetMessageHistory(ChatHistory, player.ConnectionId);
    }

    public void RemovePlayer(IPlayer player)
    {
        Players.Remove(player);

        if (Players.Count == 0)
            RoomEmpty?.Invoke(this);
    }

    public bool HasPlayers()
    {
        return Players.Count > 0;
    }

    public bool HasPlayer(IPlayer player)
    {
        return Players.Contains(player);
    }

    public bool HasPlayerWithName(string playerName)
    {
        return Players.Any(p => p.Name == playerName);
    }

    public Task AddMessage(ChatMessage chatMessage)
    {
        ChatHistory.Add(chatMessage);
        return _roomNotifier.SendMessage(
            chatMessage.AuthorName,
            chatMessage.Message,
            Players.Select(p => p.ConnectionId).ToArray()
        );
    }

    public IReadOnlyCollection<ChatMessage> GetMessageHistory()
    {
        return ChatHistory;
    }

    public IReadOnlyCollection<IPlayer> GetPlayers()
    {
        return Players;
    }
}
