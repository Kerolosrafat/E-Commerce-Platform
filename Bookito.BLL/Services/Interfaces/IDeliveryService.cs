using Bookito.BLL.DTOs;

namespace Bookito.BLL.Services.Interfaces;

public interface IDeliveryService
{
    Task<List<DeliveryDto>> GetAllDeliveriesAsync(string? status = null);
    Task<List<DeliveryDto>> GetAssignedDeliveriesAsync(string deliveryAgentId);
    Task<DeliveryDto?> GetDeliveryByIdAsync(int deliveryId);
    Task<DeliveryDto?> GetDeliveryByOrderIdAsync(int orderId);
    Task<bool> UpdateDeliveryStatusAsync(UpdateDeliveryRequestDto request);
    Task<bool> AssignDeliveryAgentAsync(int deliveryId, string deliveryAgentId);
}
