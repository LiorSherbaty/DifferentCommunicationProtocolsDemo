public class HttpSender : IMessageSender
{
    private readonly HttpClient _client;
    public string Type => "HTTP";

    public HttpSender(HttpClient client)
    {
        _client = client;
    }

    public async Task<string> SendMessageAsync(string message)
    {
        return await _client.GetStringAsync("/message");
    }
}