using Bookito.BLL.DTOs;

namespace Bookito.Web.ViewModels;

public class CartViewModel
{
    public CartSummaryDto Cart { get; set; } = new();
    public List<ProductDto> Recommendations { get; set; } = new();
}

public class CartUpdateAjaxRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class CartAjaxResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int CartCount { get; set; }
    public decimal Subtotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal GrandTotal { get; set; }
    public decimal LineTotal { get; set; }
    public bool ComplimentaryBookmark { get; set; }
    public int ItemQuantity { get; set; }
    public int StockAvailable { get; set; }
}
