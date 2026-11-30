namespace Bookito.BLL.DTOs;

public class DeliveryDto
{
    public int DeliveryId { get; set; }
    public int OrderId { get; set; }
    public string DeliveryAddress { get; set; } = string.Empty;
    public DateTime? DeliveryDate { get; set; }
    public string DeliveryStatus { get; set; } = string.Empty;
    public string? TrackingNumber { get; set; }
    public string? DeliveryNotes { get; set; }
    public string? AssignedDeliveryAgentId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerPhone { get; set; }
    public decimal OrderTotal { get; set; }
}

public class UpdateDeliveryRequestDto
{
    public int DeliveryId { get; set; }
    public string DeliveryStatus { get; set; } = string.Empty;
    public string? TrackingNumber { get; set; }
    public string? DeliveryNotes { get; set; }
    public DateTime? DeliveryDate { get; set; }
    public string? DeliveryAgentId { get; set; }
}
