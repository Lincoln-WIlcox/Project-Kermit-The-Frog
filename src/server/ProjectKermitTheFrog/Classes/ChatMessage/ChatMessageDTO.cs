using ProjectKermitTheFrog;

public class ChatMessageDTO
{
    public string AuthorName { get; set; }
    public string Message { get; set; }

    public ChatMessageDTO(string authorName, string message)
    {
        AuthorName = authorName;
        Message = message;
    }

    public ChatMessageDTO(ChatMessage chatMessage)
    {
        AuthorName = chatMessage.Player.Name;
        Message = chatMessage.Message;
    }
}
