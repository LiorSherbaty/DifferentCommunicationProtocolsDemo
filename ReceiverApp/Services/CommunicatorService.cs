using Grpc.Core;
using Communication; // Use the namespace from the .proto file

namespace ReceiverApp.Services;

public class CommunicatorService : Communicator.CommunicatorBase
{
    public override Task<MessageReply> SendMessage(MessageRequest request, ServerCallContext context)
    {
        Console.WriteLine("--> gRPC request received.");
        return Task.FromResult(new MessageReply
        {
            Result = "Success using PROTOBUF"
        });
    }
}