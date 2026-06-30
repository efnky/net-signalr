using net_signalr;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();

var app = builder.Build();

// Root endpoint for HTTP health/identification.
app.MapGet("/", () => "net-signalr (SignalR hub at /hub, WebSocket upgrade + sticky session)");

// SignalR hub — requires WebSocket upgrade and sticky sessions across replicas.
app.MapHub<ChatHub>("/hub");

app.Run();
