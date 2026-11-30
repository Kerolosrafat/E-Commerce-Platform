using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookito.Domain.Entities;

[Table("Order")]
public class Order
{
    [Key]
    [Column("order_id")]
    public int OrderId { get; set; }

    [Column("orderDate")]
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    [Required]
    [Column("userID")]
    public string UserId { get; set; } = string.Empty;

    [Column("TotalPrice", TypeName = "decimal(18,2)")]
    public decimal TotalPrice { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("OrderStatus")]
    public string OrderStatus { get; set; } = Enums.OrderStatus.Pending;

    // Additional Tracking and Shipping Snapshot
    [MaxLength(200)]
    public string? StripeSessionId { get; set; }

    [MaxLength(200)]
    public string? StripePaymentIntentId { get; set; }

    [MaxLength(200)]
    public string? CustomerName { get; set; }

    [MaxLength(200)]
    public string? CustomerEmail { get; set; }

    [MaxLength(50)]
    public string? CustomerPhone { get; set; }

    [MaxLength(500)]
    public string? ShippingAddress { get; set; }

    [MaxLength(500)]
    public string? OrderNotes { get; set; }

    public bool ComplimentaryBookmark { get; set; } = true;

    [MaxLength(50)]
    public string ShippingMethod { get; set; } = "Standard Archival Courier";

    // Navigation Properties
    [ForeignKey(nameof(UserId))]
    public virtual ApplicationUser? User { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public virtual Delivery? Delivery { get; set; }
}
