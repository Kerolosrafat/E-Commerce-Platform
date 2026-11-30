using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookito.Domain.Entities;

[Table("Payment")]
public class Payment
{
    [Key]
    [Column("paymentID")]
    public int PaymentId { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("method")]
    public string Method { get; set; } = "Stripe";

    [Column("amount", TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Column("orderID")]
    public int OrderId { get; set; }

    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

    [MaxLength(200)]
    public string? TransactionId { get; set; }

    [MaxLength(50)]
    public string Status { get; set; } = "Pending";

    // Navigation Properties
    [ForeignKey(nameof(OrderId))]
    public virtual Order? Order { get; set; }
}
