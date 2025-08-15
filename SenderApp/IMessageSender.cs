public interface IMessageSender
{
    Task<string> SendMessageAsync(string message);
    string Type { get; }
}