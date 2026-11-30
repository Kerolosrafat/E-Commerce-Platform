using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Bookito.BLL.DTOs;

namespace Bookito.Web.ViewModels;

public class AdminDashboardViewModel
{
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int TotalProducts { get; set; }
    public int LowStockProductsCount { get; set; }
    public List<OrderDto> RecentOrders { get; set; } = new();
    public List<ProductDto> LowStockProducts { get; set; } = new();
}

public class ProductFormViewModel
{
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [MaxLength(200)]
    [Display(Name = "Folio Title")]
    public string ProductName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Author is required.")]
    [MaxLength(150)]
    [Display(Name = "Author")]
    public string Author { get; set; } = string.Empty;

    [MaxLength(150)]
    [Display(Name = "Translator (Optional)")]
    public string? Translator { get; set; }

    [MaxLength(150)]
    [Display(Name = "Publisher / Imprint")]
    public string Publisher { get; set; } = "Bookito Archival Editions";

    [MaxLength(100)]
    [Display(Name = "Binding Format")]
    public string BindingFormat { get; set; } = "Hardcover (Clothbound)";

    [MaxLength(50)]
    [Display(Name = "ISBN-13")]
    public string ISBN { get; set; } = "978-0-00000-000-0";

    [MaxLength(50)]
    [Display(Name = "Language (e.g. Arabic, English)")]
    public string Language { get; set; } = "English";

    [Display(Name = "Publication Year")]
    public int? PublicationYear { get; set; }

    [Display(Name = "Page Extent")]
    public int Pages { get; set; } = 380;

    [Display(Name = "Archival Rating (1.0 - 5.0)")]
    public double Rating { get; set; } = 4.8;

    [Display(Name = "Curatorial Badge (e.g. Autumn Bestseller, Staff Pick)")]
    public string Badge { get; set; } = "Curator's Choice";

    [Display(Name = "Signed Folio Edition")]
    public bool IsSignedCopy { get; set; }

    [Display(Name = "Feature on Showcase / Home")]
    public bool IsFeatured { get; set; }

    [Required(ErrorMessage = "Description / Synopsis is required.")]
    [MaxLength(3000)]
    [Display(Name = "Synopsis & Historical Context")]
    public string Description { get; set; } = string.Empty;

    [MaxLength(500)]
    [Display(Name = "Editorial Pull Quote")]
    public string? EditorialQuote { get; set; }

    [MaxLength(500)]
    [Display(Name = "Reader Review Pull Quote")]
    public string? ReaderReviewQuote { get; set; }

    [Required(ErrorMessage = "Price is required.")]
    [Range(0.01, 10000.00, ErrorMessage = "Price must be between 0.01 and 10,000.")]
    [Display(Name = "Acquisition Price (£)")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Stock quantity is required.")]
    [Range(0, 100000, ErrorMessage = "Quantity must be non-negative.")]
    [Display(Name = "Archive Copies in Stock")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "Aisle/Category is required.")]
    [Display(Name = "Curated Aisle / Genre")]
    public int CategoryId { get; set; }

    [Display(Name = "Current Cover Image URL")]
    public string? ImageURL { get; set; }

    [Display(Name = "Upload Cover Art")]
    public IFormFile? ImageFile { get; set; }

    public List<CategoryDto> AvailableCategories { get; set; } = new();
}

public class CategoryFormViewModel
{
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Genre / Aisle Name is required.")]
    [MaxLength(100)]
    [Display(Name = "Aisle / Genre Name")]
    public string CategoryName { get; set; } = string.Empty;

    [MaxLength(100)]
    [Display(Name = "URL Slug (e.g. arabic-literature, fiction)")]
    public string? Slug { get; set; }

    [MaxLength(500)]
    [Display(Name = "Curatorial Scope & Description")]
    public string? Description { get; set; }

    [MaxLength(100)]
    [Display(Name = "Bootstrap Icon Class (e.g. bi bi-book, bi bi-mortarboard)")]
    public string? IconClass { get; set; }
}

public class AdminOrderStatusUpdateModel
{
    public int OrderId { get; set; }
    public string Status { get; set; } = string.Empty;
}
