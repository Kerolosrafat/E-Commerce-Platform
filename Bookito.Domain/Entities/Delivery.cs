using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookito.Domain.Entities;

[Table("Delivery")]
public class Delivery
{
    [Key]
    [Column("deliveryID")]
    public int DeliveryId { get; set; }

    [Required]
    [MaxLength(500)]
    [Column("deliveryAddress")]
    public string DeliveryAddress { get; set; } = string.Empty;

    [Column("deliveryDate")]
    public DateTime? DeliveryDate { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("deliveryStatus")]
    public string DeliveryStatus { get; set; } = Enums.DeliveryStatus.Pending;

    [Column("orderID")]
    public int OrderId { get; set; }

    [MaxLength(100)]
    public string? TrackingNumber { get; set; }

    [MaxLength(500)]
    public string? DeliveryNotes { get; set; }

    [MaxLength(450)]
    public string? AssignedDeliveryAgentId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation Properties (1:1 with Order)
    [ForeignKey(nameof(OrderId))]
    public virtual Order? Order { get; set; }
}
