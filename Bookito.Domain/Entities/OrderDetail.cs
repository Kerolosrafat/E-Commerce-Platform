using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookito.Domain.Entities;

[Table("OrderDetails")]
public class OrderDetail
{
    [Key]
    [Column("orderDelID")]
    public int OrderDetailId { get; set; }

    [Column("orderID")]
    public int OrderId { get; set; }

    [Column("productID")]
    public int ProductId { get; set; }

    [Column("quantity")]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Column("unitPrice", TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("status")]
    public string Status { get; set; } = "Pending";

    // Navigation Properties
    [ForeignKey(nameof(OrderId))]
    public virtual Order? Order { get; set; }

    [ForeignKey(nameof(ProductId))]
    public virtual Product? Product { get; set; }
}
