namespace ProjectKermitTheFrog;

public interface IRoomNotifier
{
    Task SendMessage(string playerName, string message, IReadOnlyCollection<string> connectionIds);
    Task SetMessageHistory(IReadOnlyCollection<ChatMessage> chatHistory, string connectionId);
}
