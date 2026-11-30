using Microsoft.EntityFrameworkCore;
using Bookito.BLL.DTOs;
using Bookito.BLL.Services.Interfaces;
using Bookito.DAL.Repositories;
using Bookito.Domain.Entities;
using Bookito.Domain.Enums;

namespace Bookito.BLL.Services.Implementations;

public class DeliveryService : IDeliveryService
{
    private readonly IUnitOfWork _unitOfWork;

    public DeliveryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<DeliveryDto>> GetAllDeliveriesAsync(string? status = null)
    {
        var query = _unitOfWork.Deliveries.Query()
            .AsNoTracking()
            .Include(d => d.Order)
                .ThenInclude(o => o.User)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(d => d.DeliveryStatus == status);
        }

        var deliveries = await query.OrderByDescending(d => d.CreatedAt).ToListAsync();
        return deliveries.Select(MapToDeliveryDto).ToList();
    }

    public async Task<List<DeliveryDto>> GetAssignedDeliveriesAsync(string deliveryAgentId)
    {
        var deliveries = await _unitOfWork.Deliveries.Query()
            .AsNoTracking()
            .Include(d => d.Order)
                .ThenInclude(o => o.User)
            .Where(d => d.AssignedDeliveryAgentId == deliveryAgentId || d.DeliveryStatus == DeliveryStatus.Pending)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();

        return deliveries.Select(MapToDeliveryDto).ToList();
    }

    public async Task<DeliveryDto?> GetDeliveryByIdAsync(int deliveryId)
    {
        var delivery = await _unitOfWork.Deliveries.Query()
            .AsNoTracking()
            .Include(d => d.Order)
                .ThenInclude(o => o.User)
            .FirstOrDefaultAsync(d => d.DeliveryId == deliveryId);

        return delivery == null ? null : MapToDeliveryDto(delivery);
    }

    public async Task<DeliveryDto?> GetDeliveryByOrderIdAsync(int orderId)
    {
        var delivery = await _unitOfWork.Deliveries.Query()
            .AsNoTracking()
            .Include(d => d.Order)
                .ThenInclude(o => o.User)
            .FirstOrDefaultAsync(d => d.OrderId == orderId);

        return delivery == null ? null : MapToDeliveryDto(delivery);
    }

    public async Task<bool> UpdateDeliveryStatusAsync(UpdateDeliveryRequestDto request)
    {
        var delivery = await _unitOfWork.Deliveries.Query()
            .Include(d => d.Order)
            .FirstOrDefaultAsync(d => d.DeliveryId == request.DeliveryId);

        if (delivery == null) return false;

        delivery.DeliveryStatus = request.DeliveryStatus;
        delivery.UpdatedAt = DateTime.UtcNow;

        if (!string.IsNullOrWhiteSpace(request.TrackingNumber))
        {
            delivery.TrackingNumber = request.TrackingNumber;
        }

        if (!string.IsNullOrWhiteSpace(request.DeliveryNotes))
        {
            delivery.DeliveryNotes = request.DeliveryNotes;
        }

        if (!string.IsNullOrWhiteSpace(request.DeliveryAgentId))
        {
            delivery.AssignedDeliveryAgentId = request.DeliveryAgentId;
        }

        if (request.DeliveryDate.HasValue)
        {
            delivery.DeliveryDate = request.DeliveryDate.Value;
        }

        // Synchronize Order status
        if (delivery.Order != null)
        {
            if (request.DeliveryStatus == DeliveryStatus.Shipped)
            {
                delivery.Order.OrderStatus = OrderStatus.Shipped;
            }
            else if (request.DeliveryStatus == DeliveryStatus.Delivered)
            {
                delivery.Order.OrderStatus = OrderStatus.Delivered;
            }
            else if (request.DeliveryStatus == DeliveryStatus.Cancelled)
            {
                delivery.Order.OrderStatus = OrderStatus.Cancelled;
            }
        }

        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AssignDeliveryAgentAsync(int deliveryId, string deliveryAgentId)
    {
        var delivery = await _unitOfWork.Deliveries.GetByIdAsync(deliveryId);
        if (delivery == null) return false;

        delivery.AssignedDeliveryAgentId = deliveryAgentId;
        delivery.UpdatedAt = DateTime.UtcNow;

        if (delivery.DeliveryStatus == DeliveryStatus.Pending)
        {
            delivery.DeliveryStatus = DeliveryStatus.Shipped;
            var order = await _unitOfWork.Orders.GetByIdAsync(delivery.OrderId);
            if (order != null && order.OrderStatus == OrderStatus.PaidProcessing)
            {
                order.OrderStatus = OrderStatus.Shipped;
            }
        }

        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    private static DeliveryDto MapToDeliveryDto(Delivery delivery)
    {
        return new DeliveryDto
        {
            DeliveryId = delivery.DeliveryId,
            OrderId = delivery.OrderId,
            DeliveryAddress = delivery.DeliveryAddress,
            DeliveryDate = delivery.DeliveryDate,
            DeliveryStatus = delivery.DeliveryStatus,
            TrackingNumber = delivery.TrackingNumber,
            DeliveryNotes = delivery.DeliveryNotes,
            AssignedDeliveryAgentId = delivery.AssignedDeliveryAgentId,
            CreatedAt = delivery.CreatedAt,
            UpdatedAt = delivery.UpdatedAt,
            CustomerName = delivery.Order?.CustomerName ?? $"{delivery.Order?.User?.FName} {delivery.Order?.User?.LName}",
            CustomerPhone = delivery.Order?.CustomerPhone ?? delivery.Order?.User?.PhoneNumber,
            OrderTotal = delivery.Order?.TotalPrice ?? 0
        };
    }
}
