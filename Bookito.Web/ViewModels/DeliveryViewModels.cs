using System.ComponentModel.DataAnnotations;
using Bookito.BLL.DTOs;

namespace Bookito.Web.ViewModels;

public class DeliveryPortalViewModel
{
    public List<DeliveryDto> Deliveries { get; set; } = new();
    public string CurrentFilter { get; set; } = "All";
    public int PendingCount { get; set; }
    public int ShippedCount { get; set; }
    public int DeliveredCount { get; set; }
}

public class DeliveryStatusEditViewModel
{
    public int DeliveryId { get; set; }
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Archival Courier Status")]
    public string DeliveryStatus { get; set; } = string.Empty;

    [Display(Name = "Tracking Waybill Number")]
    public string? TrackingNumber { get; set; }

    [Display(Name = "Courier Notes / Dispatch Remarks")]
    public string? DeliveryNotes { get; set; }

    [Display(Name = "Delivery Completed Date")]
    public DateTime? DeliveryDate { get; set; }
}
