using Bookito.BLL.DTOs;

namespace Bookito.Web.ViewModels;

public class WishlistViewModel
{
    public WishlistSummaryDto Wishlist { get; set; } = new();
    public List<ProductDto> Recommendations { get; set; } = new();
}

public class WishlistAjaxResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int WishlistCount { get; set; }
    public bool IsInWishlist { get; set; }
}
