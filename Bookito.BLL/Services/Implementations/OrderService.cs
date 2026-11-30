using Microsoft.EntityFrameworkCore;
using Bookito.BLL.DTOs;
using Bookito.BLL.Services.Interfaces;
using Bookito.DAL.Repositories;
using Bookito.Domain.Entities;
using Bookito.Domain.Enums;

namespace Bookito.BLL.Services.Implementations;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OrderDto> CreateOrderFromCartAsync(string userId, CheckoutRequestDto checkoutDto, CartSummaryDto cartSummary)
    {
        if (cartSummary == null || !cartSummary.Items.Any())
        {
            throw new InvalidOperationException("Cannot create order from an empty cart.");
        }

        // Validate stock availability before creating order
        foreach (var item in cartSummary.Items)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
            if (product == null || product.Quantity < item.Quantity)
            {
                throw new InvalidOperationException($"Folio '{item.ProductName}' has insufficient stock. Available: {product?.Quantity ?? 0}");
            }
        }

        var order = new Order
        {
            UserId = userId,
            OrderDate = DateTime.UtcNow,
            TotalPrice = cartSummary.GrandTotal,
            OrderStatus = OrderStatus.Pending,
            ComplimentaryBookmark = checkoutDto.ComplimentaryBookmark,
            ShippingMethod = checkoutDto.ShippingMethod,
            CustomerName = checkoutDto.CustomerName,
            CustomerEmail = checkoutDto.CustomerEmail,
            CustomerPhone = checkoutDto.CustomerPhone,
            ShippingAddress = checkoutDto.ShippingAddress,
            OrderNotes = checkoutDto.OrderNotes
        };

        foreach (var item in cartSummary.Items)
        {
            order.OrderDetails.Add(new OrderDetail
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                Status = "Pending"
            });
        }

        await _unitOfWork.Orders.AddAsync(order);
        await _unitOfWork.SaveChangesAsync();

        return MapToOrderDto(order);
    }

    public async Task<OrderDto?> GetOrderByIdAsync(int orderId, string? userId = null)
    {
        var query = _unitOfWork.Orders.Query()
            .AsNoTracking()
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
            .Include(o => o.Delivery)
            .Include(o => o.Payments)
            .Where(o => o.OrderId == orderId);

        if (!string.IsNullOrEmpty(userId))
        {
            query = query.Where(o => o.UserId == userId);
        }

        var order = await query.FirstOrDefaultAsync();
        return order == null ? null : MapToOrderDto(order);
    }

    public async Task<OrderDto?> GetOrderByStripeSessionIdAsync(string sessionId)
    {
        var order = await _unitOfWork.Orders.Query()
            .AsNoTracking()
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
            .Include(o => o.Delivery)
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.StripeSessionId == sessionId);

        return order == null ? null : MapToOrderDto(order);
    }

    public async Task<List<OrderDto>> GetUserOrdersAsync(string userId)
    {
        var orders = await _unitOfWork.Orders.Query()
            .AsNoTracking()
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
            .Include(o => o.Delivery)
            .Include(o => o.Payments)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        return orders.Select(MapToOrderDto).ToList();
    }

    public async Task<List<OrderDto>> GetAllOrdersAsync()
    {
        var orders = await _unitOfWork.Orders.Query()
            .AsNoTracking()
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
            .Include(o => o.Delivery)
            .Include(o => o.Payments)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        return orders.Select(MapToOrderDto).ToList();
    }

    public async Task<bool> UpdateOrderStatusAsync(int orderId, string newStatus)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
        if (order == null) return false;

        // Valid transitions check
        if (!IsValidTransition(order.OrderStatus, newStatus))
        {
            throw new InvalidOperationException($"Invalid status transition from {order.OrderStatus} to {newStatus}");
        }

        order.OrderStatus = newStatus;

        // If status moved to Shipped or Delivered, synchronize Delivery record
        if (newStatus == OrderStatus.Shipped || newStatus == OrderStatus.Delivered)
        {
            var delivery = await _unitOfWork.Deliveries.Query().FirstOrDefaultAsync(d => d.OrderId == orderId);
            if (delivery != null)
            {
                delivery.DeliveryStatus = newStatus == OrderStatus.Shipped 
                    ? DeliveryStatus.Shipped 
                    : DeliveryStatus.Delivered;
                delivery.UpdatedAt = DateTime.UtcNow;
                if (newStatus == OrderStatus.Delivered)
                {
                    delivery.DeliveryDate ??= DateTime.UtcNow;
                }
            }
        }

        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CancelOrderAsync(int orderId, string? userId = null)
    {
        var order = await _unitOfWork.Orders.Query()
            .Include(o => o.OrderDetails)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

        if (order == null) return false;

        if (!string.IsNullOrEmpty(userId) && order.UserId != userId)
        {
            return false;
        }

        // Only Pending or PaidProcessing orders can be cancelled
        if (order.OrderStatus != OrderStatus.Pending && order.OrderStatus != OrderStatus.PaidProcessing)
        {
            return false;
        }

        // If stock was already deducted (PaidProcessing), restock the items!
        if (order.OrderStatus == OrderStatus.PaidProcessing)
        {
            foreach (var detail in order.OrderDetails)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(detail.ProductId);
                if (product != null)
                {
                    product.Quantity += detail.Quantity;
                }
            }
        }

        order.OrderStatus = OrderStatus.Cancelled;
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    private static bool IsValidTransition(string current, string next)
    {
        if (current == next) return true;

        return current switch
        {
            OrderStatus.Pending => next == OrderStatus.PaidProcessing || next == OrderStatus.Cancelled,
            OrderStatus.PaidProcessing => next == OrderStatus.Shipped || next == OrderStatus.Cancelled,
            OrderStatus.Shipped => next == OrderStatus.Delivered,
            OrderStatus.Delivered => false, // Terminal
            OrderStatus.Cancelled => false, // Terminal
            _ => false
        };
    }

    private static OrderDto MapToOrderDto(Order order)
    {
        return new OrderDto
        {
            OrderId = order.OrderId,
            OrderDate = order.OrderDate,
            UserId = order.UserId,
            CustomerName = order.CustomerName ?? string.Empty,
            CustomerEmail = order.CustomerEmail ?? string.Empty,
            CustomerPhone = order.CustomerPhone ?? string.Empty,
            ShippingAddress = order.ShippingAddress ?? string.Empty,
            ShippingMethod = order.ShippingMethod ?? "Archival Courier Express (Tracked)",
            ComplimentaryBookmark = order.ComplimentaryBookmark,
            OrderNotes = order.OrderNotes,
            TotalPrice = order.TotalPrice,
            OrderStatus = order.OrderStatus,
            StripeSessionId = order.StripeSessionId,
            StripePaymentIntentId = order.StripePaymentIntentId,
            Items = order.OrderDetails.Select(od => new OrderItemDto
            {
                OrderDetailId = od.OrderDetailId,
                ProductId = od.ProductId,
                ProductName = od.Product?.ProductName ?? $"Folio #{od.ProductId}",
                Author = od.Product?.Author ?? string.Empty,
                BindingFormat = od.Product?.BindingFormat ?? string.Empty,
                ImageURL = od.Product?.ImageURL ?? "/images/books/the-secret-history.svg",
                Quantity = od.Quantity,
                UnitPrice = od.UnitPrice,
                Status = od.Status
            }).ToList(),
            Delivery = order.Delivery == null ? null : new DeliveryDto
            {
                DeliveryId = order.Delivery.DeliveryId,
                OrderId = order.Delivery.OrderId,
                DeliveryAddress = order.Delivery.DeliveryAddress,
                DeliveryDate = order.Delivery.DeliveryDate,
                DeliveryStatus = order.Delivery.DeliveryStatus,
                TrackingNumber = order.Delivery.TrackingNumber,
                DeliveryNotes = order.Delivery.DeliveryNotes,
                AssignedDeliveryAgentId = order.Delivery.AssignedDeliveryAgentId,
                CreatedAt = order.Delivery.CreatedAt,
                UpdatedAt = order.Delivery.UpdatedAt
            },
            Payment = order.Payments.OrderByDescending(p => p.PaymentDate).Select(p => new PaymentDto
            {
                PaymentId = p.PaymentId,
                Method = p.Method,
                Amount = p.Amount,
                PaymentDate = p.PaymentDate,
                TransactionId = p.TransactionId,
                Status = p.Status
            }).FirstOrDefault()
        };
    }
}
