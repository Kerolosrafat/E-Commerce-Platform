using Bookito.BLL.DTOs;

namespace Bookito.BLL.Services.Interfaces;

public interface IOrderService
{
    Task<OrderDto> CreateOrderFromCartAsync(string userId, CheckoutRequestDto checkoutDto, CartSummaryDto cartSummary);
    Task<OrderDto?> GetOrderByIdAsync(int orderId, string? userId = null);
    Task<OrderDto?> GetOrderByStripeSessionIdAsync(string sessionId);
    Task<List<OrderDto>> GetUserOrdersAsync(string userId);
    Task<List<OrderDto>> GetAllOrdersAsync();
    Task<bool> UpdateOrderStatusAsync(int orderId, string newStatus);
    Task<bool> CancelOrderAsync(int orderId, string? userId = null);
}
