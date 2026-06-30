using Microsoft.AspNetCore.SignalR;

namespace net_signalr;

public class ChatHub : Hub
{
    public Task Send(string user, string message) =>
        Clients.All.SendAsync("ReceiveMessage", user, message);
}
