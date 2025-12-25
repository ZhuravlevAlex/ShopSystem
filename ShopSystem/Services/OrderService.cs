using Microsoft.EntityFrameworkCore;
using Orders.Service.Data;
using Orders.Service.Models;

namespace Orders.Service.Services;

public class OrderService : IOrderService
{
    private readonly OrdersDbContext _context;
    private readonly ILogger<OrderService> _logger;

    public OrderService(OrdersDbContext context, ILogger<OrderService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request)
    {
        try
        {
            var order = new Order
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                Amount = request.Amount,
                Description = request.Description,
                Status = OrderStatus.New,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Order created: {OrderId} for user: {UserId}", order.Id, order.UserId);

            // автоматически считаем оплаченным
            order.Status = OrderStatus.Finished;
            order.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return MapToResponse(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating order for user: {UserId}", request.UserId);
            throw;
        }
    }

    public async Task<List<OrderResponse>> GetOrdersAsync(Guid userId)
    {
        try
        {
            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return orders.Select(MapToResponse).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting orders for user: {UserId}", userId);
            throw;
        }
    }

    public async Task<OrderResponse?> GetOrderAsync(Guid orderId)
    {
        try
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null)
            {
                _logger.LogWarning("Order not found: {OrderId}", orderId);
                return null;
            }

            return MapToResponse(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting order: {OrderId}", orderId);
            throw;
        }
    }

    private static OrderResponse MapToResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            UserId = order.UserId,
            Amount = order.Amount,
            Description = order.Description,
            Status = order.Status.ToString(),
            CreatedAt = order.CreatedAt
        };
    }
}