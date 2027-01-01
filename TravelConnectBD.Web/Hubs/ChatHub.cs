using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace TravelConnectBD.Web.Hubs;

[Authorize]
public class ChatHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrEmpty(userId))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"user:{userId}");
        }
        await base.OnConnectedAsync();
    }

    public Task JoinGroupChat(int groupId)
        => Groups.AddToGroupAsync(Context.ConnectionId, $"group:{groupId}");

    public Task LeaveGroupChat(int groupId)
        => Groups.RemoveFromGroupAsync(Context.ConnectionId, $"group:{groupId}");
}
