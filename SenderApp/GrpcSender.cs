using Grpc.Net.Client;
using Communication; // Use the namespace from the .proto file

public class GrpcSender : IMessageSender
{
    private readonly Communicator.CommunicatorClient _client;
    public string Type => "PROTOBUF";

    public GrpcSender(GrpcChannel channel)
    {
        _client = new Communicator.CommunicatorClient(channel);
    }

    public async Task<string> SendMessageAsync(string message)
    {
        var reply = await _client.SendMessageAsync(new MessageRequest { Message = message });
        return reply.Result;
    }
}