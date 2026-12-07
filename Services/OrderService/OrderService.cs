using AddisEats.Api.Models;
using AddisEats.Api.DTOs;
using AddisEats.Api.Common;
using AddisEats.Api.Services.RestaurantService;
using AddisEats.Api.Services.HubNotificationService;

namespace AddisEats.Api.Services.OrderService;

public class OrderService : IOrderService
{
    //private static readonly List<Order> _orders = new List<Order>();
    private static readonly List<Order> _orders = new List<Order>()
    {
        new Order
        {
            Id = 1,
            RestaurantId= 1,
            MenuItemId = 1,
            CustomerId = 1,
            DeliveryAddress = "Addis Ababa, Ehiopia",
            CustomerPhone = "0911234567",
            Quantity = 2,
            TotalAmount= 100.00m,
            Status = "Pending"
        },
        new Order
        {
            Id =2,
            RestaurantId = 2,
            MenuItemId= 3,
            CustomerId = 2,
            DeliveryAddress = "Los Angles, CA, USA",
            CustomerPhone = "555-123-4567",
            Quantity = 1,
            TotalAmount = 50.00m,
            Status = "Pending"
        }
        
    };

    private static int _nextId = 1;
    private readonly IRestaurantService _restaurantService;
    private readonly OrderNotifier _notifier;

    public OrderService(IRestaurantService restaurantService, OrderNotifier notifier)
    {
        _restaurantService = restaurantService;
        _notifier = notifier;
    }

    public Order? GetById(int id)
    {
        return _orders.FirstOrDefault(ob => ob.Id == id);
    }

    public Result<Order> CreateOrder(CreateOrderDTO createDTO)
    {
        var restaurant = _restaurantService.GetRestaurantById(createDTO.RestaurantId);
        if (restaurant is null) {
            return Result<Order>.Fail("RESTAURANT_NOT_FOUND", "The selecte restaurant does not exist.", 404);
        }
        Order o = new Order
        {
            Id = _nextId++,
            RestaurantId = createDTO.RestaurantId,
            MenuItemId = createDTO.MenuItemId,
            CustomerName = createDTO.CustomerName,
            DeliveryAddress = createDTO.DeliveryAddress,
            CustomerPhone = createDTO.CustomerPhone,
            Quantity = createDTO.Quantity,
            TotalAmount = createDTO.TotalAmount,
        };

        _orders.Add(o);
        return Result<Order>.Ok(o);// this Ok is not the status function Ok it is from the common result like fail
    }

    public async Task<Result<Order>> UpdateOrderStatus(int orderId, string newStatus)
    {
        var order = _orders.FirstOrDefault(o => o.Id == orderId);

        if(order is null)
        {
            return Result<Order>.Fail("ORDER_NOT_FOUND", "The specified order does not exist", 404);

        }
        order.Status = newStatus;
        _notifier.StatusChangedAsync(orderId, newStatus);

        return Result<Order>.Ok(order);
    }
}
 