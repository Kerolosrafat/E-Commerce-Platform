namespace Bookito.BLL.DTOs;

public class WishlistItemDto
{
    public int WishlistItemId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string BindingFormat { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public string Badge { get; set; } = string.Empty;
    public string ImageURL { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public bool InStock { get; set; }
    public DateTime AddedDate { get; set; }
    public string? Notes { get; set; }
}

public class GenreShareDto
{
    public string GenreName { get; set; } = string.Empty;
    public int Percentage { get; set; }
    public int Count { get; set; }
}

public class ReadingHorizonDto
{
    public List<GenreShareDto> Genres { get; set; } = new();
    public string PrimaryFocus { get; set; } = "Dark Academia & Speculative";
    public string SummaryText { get; set; } = "Your reading horizon currently leans towards scholarly mystery and speculative fiction.";
}

public class WishlistSummaryDto
{
    public int WishlistId { get; set; }
    public string Title { get; set; } = "Saved Books";
    public string? UserId { get; set; }
    public List<WishlistItemDto> Items { get; set; } = new();
    public int TotalItems => Items.Count;
    public decimal TotalValue => Items.Sum(i => i.Price);
    public int InStockCount => Items.Count(i => i.InStock);
    public ReadingHorizonDto ReadingHorizon { get; set; } = new();
}
