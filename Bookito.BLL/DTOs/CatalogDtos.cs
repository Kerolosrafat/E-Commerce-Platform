namespace Bookito.BLL.DTOs;

public class CatalogFilterParams
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string? CategorySlug { get; set; }
    public string? Language { get; set; } // "Arabic", "English"
    public string? BindingFormat { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? SortBy { get; set; } // "price_asc", "price_desc", "rating", "newest", "title_asc"
    public bool? IsFeatured { get; set; }
    public bool? IsSignedCopy { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 9;
}

public class ProductDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? Translator { get; set; }
    public string Publisher { get; set; } = string.Empty;
    public string BindingFormat { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int Pages { get; set; }
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public string Badge { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? EditorialQuote { get; set; }
    public string? ReaderReviewQuote { get; set; }
    public bool IsSignedCopy { get; set; }
    public bool IsFeatured { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public string ImageURL { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? CategorySlug { get; set; }
    public string Language { get; set; } = "English";
    public int? PublicationYear { get; set; }
    public bool InStock => Quantity > 0;
}

public class CategoryDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public string? IconClass { get; set; }
    public int ProductCount { get; set; }
}

public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = new List<T>();
    public int TotalItems { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalItems / (PageSize > 0 ? PageSize : 1));
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}
