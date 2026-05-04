using Microsoft.AspNetCore.SignalR;

namespace ProjektZTPAI2.Hubs;

public class ClassProgressHub : Hub
{
    public async Task JoinClassGroup(int classId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"class-{classId}");
    }

    public async Task LeaveClassGroup(int classId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"class-{classId}");
    }
}
