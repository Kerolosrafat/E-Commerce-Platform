using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookito.Domain.Entities;

[Table("WishlistItems")]
public class WishlistItem
{
    [Key]
    public int WishlistItemId { get; set; }

    public int WishlistId { get; set; }

    public int ProductId { get; set; }

    public DateTime AddedDate { get; set; } = DateTime.UtcNow;

    [MaxLength(500)]
    public string? Notes { get; set; }

    // Navigation Properties
    [ForeignKey(nameof(WishlistId))]
    public virtual Wishlist? Wishlist { get; set; }

    [ForeignKey(nameof(ProductId))]
    public virtual Product? Product { get; set; }
}
