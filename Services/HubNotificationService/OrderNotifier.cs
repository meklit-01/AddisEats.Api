using AddisEats.Api.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace AddisEats.Api.Services.HubNotificationService;

public class OrderNotifier
{
    private readonly IHubContext<OrderHub> _hubContext;

    public OrderNotifier(IHubContext<OrderHub> hubcontext)
    {
        _hubContext = hubcontext;
    }

    public async Task StatusChangedAsync(int orderId, string status)
    {
        var groupName = $"order-{orderId}";

        var update = new
        {
            OrderId = orderId,
            Status = status
        };

        await _hubContext.Clients.Group(groupName).SendAsync("OrderStatusChanged", update);
    }
}