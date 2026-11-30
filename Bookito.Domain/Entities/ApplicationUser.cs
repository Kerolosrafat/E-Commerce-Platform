using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace Bookito.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    [Required]
    [MaxLength(100)]
    public string FName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LName { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Address { get; set; }

    [MaxLength(50)]
    public string? Role { get; set; }

    // Bookstore Patron Profile additions
    [MaxLength(150)]
    public string ReadingLocale { get; set; } = "Cambridge, UK";

    [MaxLength(100)]
    public string PatronTier { get; set; } = "Bibliophile Patron";

    [Column(TypeName = "decimal(18,2)")]
    public decimal CreditBalance { get; set; } = 24.50m;

    public int RewardPoints { get; set; } = 150;

    public int AnnualReadingGoal { get; set; } = 50;

    public int BooksReadThisYear { get; set; } = 34;

    public string FullName => $"{FName} {LName}".Trim();

    // Relationships
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();
    public virtual ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>();
}
