using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookito.Domain.Entities;

[Table("CartDetails")]
public class CartDetail
{
    [Key]
    [Column("cartDetailID")]
    public int CartDetailId { get; set; }

    [Column("cartID")]
    public int CartId { get; set; }

    [Column("productID")]
    public int ProductId { get; set; }

    [Column("quantity")]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    // Navigation Properties
    [ForeignKey(nameof(CartId))]
    public virtual Cart? Cart { get; set; }

    [ForeignKey(nameof(ProductId))]
    public virtual Product? Product { get; set; }
}
