using Microsoft.AspNetCore.SignalR;

namespace ProjectKermitTheFrog;

public interface IRoomNotifier
{
    Task SendMessage(string playerName, string message, IReadOnlyCollection<string> connectionIds);
    Task SetMessageHistory(IReadOnlyCollection<ChatMessage> chatHistory, string connectionId);
    Task SetMessagesSentCount(int count, string connectionId);
}

public class RoomNotifier<THub, TClient> : IRoomNotifier
    where THub : Hub<TClient>
    where TClient : class, IRoomClient
{
    private readonly IHubContext<THub, TClient> _hubContext;

    public RoomNotifier(IHubContext<THub, TClient> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task SendMessage(
        string playerName,
        string message,
        IReadOnlyCollection<string> connectionIds
    )
    {
        return _hubContext.Clients.Clients(connectionIds).ReceiveMessage(playerName, message);
    }

    public Task SetMessageHistory(IReadOnlyCollection<ChatMessage> chatHistory, string connectionId)
    {
        List<ChatMessageDTO> chatHistoryDTOs = chatHistory
            .Select(cm => new ChatMessageDTO(cm))
            .ToList();
        return _hubContext.Clients.Client(connectionId).SetMessageHistory(chatHistoryDTOs);
    }

    public Task SetMessagesSentCount(int count, string connectionId)
    {
        return _hubContext.Clients.Client(connectionId).SetMessagesSentCount(count);
    }
}
