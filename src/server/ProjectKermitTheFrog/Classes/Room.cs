namespace ProjectKermitTheFrog;

public class Room
{
    public List<Player> Players { get; set; } = [];
    public List<ChatMessage> ChatHistory { get; set; } = [];
    public string Name { get; set; }

    public bool HasPlayerWithName(string playerName)
    {
        return Players.Any(player => player.Name == playerName);
    }

    public void AddMessage(ChatMessage chatMessage)
    {
        ChatHistory.Add(chatMessage);
    }
}
