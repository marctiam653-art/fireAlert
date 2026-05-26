using Microsoft.AspNetCore.SignalR;

namespace FireAlert.Hubs;

public class FireHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        await Clients.Caller.SendAsync("Connected", "FireAlert Hub connecté ✓");
        await base.OnConnectedAsync();
    }
}