using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookito.Domain.Entities;

[Table("Product")]
public class Product
{
    [Key]
    [Column("productID")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("productName")]
    public string ProductName { get; set; } = string.Empty;

    [MaxLength(150)]
    public string Author { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? Translator { get; set; }

    [MaxLength(150)]
    public string Publisher { get; set; } = "Bookito Archival Editions";

    [MaxLength(100)]
    public string BindingFormat { get; set; } = "Hardcover Archival"; // e.g., "Hardcover Archival", "Deckle-Edge Paperback", "Collector's First Edition", "Signed Folio"

    [MaxLength(50)]
    public string ISBN { get; set; } = "978 0 22564 455 9";

    [MaxLength(50)]
    public string Language { get; set; } = "English"; // "English", "Arabic"

    public int? PublicationYear { get; set; }

    public int Pages { get; set; } = 384;

    public double Rating { get; set; } = 4.9;

    public int ReviewCount { get; set; } = 320;

    [MaxLength(100)]
    public string Badge { get; set; } = "Staff Pick"; // "Staff Pick", "Special Folio", "Collector's First Edition", "Rare Print"

    [MaxLength(2500)]
    [Column("description")]
    public string Description { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? EditorialQuote { get; set; }

    [MaxLength(500)]
    public string? ReaderReviewQuote { get; set; }

    public bool IsSignedCopy { get; set; } = false;

    public bool IsFeatured { get; set; } = false;

    [Column("price", TypeName = "decimal(18,2)")]
    [Range(0.01, 1000000.00)]
    public decimal Price { get; set; }

    [Column("quantity")]
    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }

    [MaxLength(1000)]
    [Column("imageURL")]
    public string ImageURL { get; set; } = "/images/books/placeholder.png";

    [Column("category_id")]
    public int CategoryId { get; set; }

    // Navigation Properties
    [ForeignKey(nameof(CategoryId))]
    public virtual Category? Category { get; set; }

    public virtual ICollection<CartDetail> CartDetails { get; set; } = new List<CartDetail>();
    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    public virtual ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
}
