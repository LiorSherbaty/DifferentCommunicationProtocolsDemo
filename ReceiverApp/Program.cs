using Microsoft.AspNetCore.Server.Kestrel.Core;
using ReceiverApp.Services;

var builder = WebApplication.CreateBuilder(args);

// --- Configure Kestrel to listen on two separate ports ---
builder.WebHost.ConfigureKestrel(options =>
{
    // Port for standard HTTP/1.1 traffic
    options.ListenAnyIP(8080, listenOptions =>
    {
        listenOptions.Protocols = HttpProtocols.Http1;
    });

    // Dedicated port exclusively for HTTP/2 (gRPC)
    options.ListenAnyIP(8081, listenOptions =>
    {
        listenOptions.Protocols = HttpProtocols.Http2;
    });
});

// Add services to the container.
builder.Services.AddGrpc();
builder.Services.AddControllers();
builder.Services.AddHostedService<RabbitMqListener>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<CommunicatorService>();
app.MapControllers();

app.Run();