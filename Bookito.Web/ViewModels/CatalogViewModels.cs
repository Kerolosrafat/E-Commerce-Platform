using Bookito.BLL.DTOs;

namespace Bookito.Web.ViewModels;

public class CatalogIndexViewModel
{
    public PagedResult<ProductDto> Products { get; set; } = new();
    public List<CategoryDto> Categories { get; set; } = new();
    public CatalogFilterParams FilterParams { get; set; } = new();
    public decimal MinPriceLimit { get; set; } = 0;
    public decimal MaxPriceLimit { get; set; } = 100;
    public List<string> AvailableFormats { get; set; } = new()
    {
        "Hardcover (Clothbound)",
        "Hardcover",
        "Deckle-Edge Paperback",
        "Paperback",
        "Deluxe Hardcover"
    };
    public string? ActiveGenreName { get; set; }
}

public class ProductDetailsViewModel
{
    public ProductDto Product { get; set; } = new();
    public List<ProductDto> RelatedProducts { get; set; } = new();
    public bool IsInWishlist { get; set; }
}

public class HomeIndexViewModel
{
    public List<CategoryDto> Categories { get; set; } = new();
    public List<ProductDto> AutumnBestsellers { get; set; } = new();
    public List<ProductDto> Recommendations { get; set; } = new();
    public List<ProductDto> SignedEditions { get; set; } = new();
    public ProductDto? HeroFeaturedBook { get; set; }
}
