namespace ProjectKermitTheFrog;

public interface IRoomClient
{
    Task ReceiveMessage(string authorName, string message);
    Task SetMessageHistory(IEnumerable<ChatMessage> messageHistory);
}
