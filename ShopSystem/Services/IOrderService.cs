using Orders.Service.Models;

namespace Orders.Service.Services;

public interface IOrderService
{
    Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request);
    Task<List<OrderResponse>> GetOrdersAsync(Guid userId);
    Task<OrderResponse?> GetOrderAsync(Guid orderId);
}