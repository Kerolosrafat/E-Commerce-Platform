using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookito.Domain.Entities;

[Table("Categories")]
public class Category
{
    [Key]
    [Column("category_ID")]
    public int CategoryId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("category_name")]
    public string CategoryName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Slug { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(255)]
    public string? IconClass { get; set; }

    // Relationship: 1:M with Product ("Has")
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
