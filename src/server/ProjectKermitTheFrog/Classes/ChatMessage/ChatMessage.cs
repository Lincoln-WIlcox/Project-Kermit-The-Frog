namespace ProjectKermitTheFrog;

public class ChatMessage
{
    public IPlayer Player { get; set; }
    public string Message { get; set; }

    public ChatMessage(IPlayer player, string message)
    {
        Player = player;
        Message = message;
    }
}
