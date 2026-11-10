using Microsoft.AspNetCore.SignalR;

namespace ProjectKermitTheFrog;

public class Room
{
    private List<Player> Players { get; set; } = [];
    private List<ChatMessage> ChatHistory { get; set; } = [];
    public string Name { get; set; }
    public event Action<Room> roomEmpty;

    private readonly IRoomNotifier _roomNotifier;

    public Room(IRoomNotifier roomNotifier)
    {
        _roomNotifier = roomNotifier;
    }

    public Task AddPlayer(Player player)
    {
        Players.Add(player);
        return _roomNotifier.SetMessageHistory(ChatHistory, player.ConnectionId);
    }

    public void RemovePlayer(Player player)
    {
        Players.Remove(player);

        if (Players.Count == 0)
            roomEmpty.Invoke(this);
    }

    public bool HasPlayer(Player player)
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
            chatMessage.Author.Name,
            chatMessage.Message,
            Players.Select(p => p.ConnectionId).ToArray()
        );
    }

    public IReadOnlyList<ChatMessage> GetMessageHistory()
    {
        return ChatHistory;
    }
}
