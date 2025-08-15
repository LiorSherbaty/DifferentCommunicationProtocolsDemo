using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Grpc.Net.Client;

// --- Setup Dependencies (Dependency Inversion) ---
var services = new ServiceCollection();

// HTTP Client setup
services.AddHttpClient<IMessageSender, HttpSender>(client =>
{
    client.BaseAddress = new Uri("http://receiverapp:8080");
});

// gRPC Client setup
// FIX: Point the gRPC channel to the new, dedicated HTTP/2 port
services.AddSingleton(services => GrpcChannel.ForAddress("http://receiverapp:8081"));
services.AddSingleton<IMessageSender, GrpcSender>();

// RabbitMQ Client setup
services.AddSingleton<IMessageSender, RabbitMqSender>();

var serviceProvider = services.BuildServiceProvider();
var senders = serviceProvider.GetServices<IMessageSender>();

// FIX: Use a Dictionary to store a list of times for each type
var results = new Dictionary<string, List<long>>();

Console.WriteLine("Choose communication type:");
Console.WriteLine("H - HTTP | R - RabbitMQ | P - PROTOBUF (gRPC) | Q - Quit");

while (true)
{
    Console.Write("> ");
    var input = Console.ReadKey().Key.ToString().ToUpper();
    Console.WriteLine();

    if (input == "Q") break;

    IMessageSender? sender = input switch
    {
        "H" => senders.FirstOrDefault(s => s is HttpSender),
        "R" => senders.FirstOrDefault(s => s is RabbitMqSender),
        "P" => senders.FirstOrDefault(s => s is GrpcSender),
        _ => null
    };

    if (sender == null)
    {
        Console.WriteLine("Invalid option.");
        continue;
    }

    var stopwatch = Stopwatch.StartNew();
    var response = await sender.SendMessageAsync("Hello");
    stopwatch.Stop();

    // FIX: Add the result to the correct list in the dictionary
    if (!results.ContainsKey(sender.Type))
    {
        results[sender.Type] = new List<long>();
    }
    results[sender.Type].Add(stopwatch.ElapsedMilliseconds);

    Console.WriteLine($"Response: '{response}' | Time: {stopwatch.ElapsedMilliseconds}ms");
}

// --- Print Detailed Results Table ---
Console.WriteLine("\n--- Communication Performance Summary ---");
Console.WriteLine($"| {"Type",-12} | {"Count",-7} | {"Shortest",-10} | {"Longest",-10} | {"Average",-10} |");
Console.WriteLine($"|--------------|---------|------------|------------|------------|");

foreach (var entry in results)
{
    var type = entry.Key;
    var times = entry.Value;

    if (times.Any())
    {
        var count = times.Count;
        var shortest = times.Min();
        var longest = times.Max();
        var average = times.Average();

        Console.WriteLine($"| {type,-12} | {count,-7} | {shortest,-10} | {longest,-10} | {average,-10:F2} |");
    }
}
Console.WriteLine("-----------------------------------------------------------------");
