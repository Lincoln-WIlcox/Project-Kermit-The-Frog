namespace ProjectKermitTheFrog;

public class ChatMessage
{
    public string AuthorName { get; set; }
    public string Message { get; set; }

    public ChatMessage(string authorName, string message)
    {
        AuthorName = authorName;
        Message = message;
    }
}
