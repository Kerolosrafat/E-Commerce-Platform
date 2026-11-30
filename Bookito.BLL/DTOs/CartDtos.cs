namespace Bookito.BLL.DTOs;

public class CartItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string BindingFormat { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public string ImageURL { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int StockAvailable { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
}

public class CartSummaryDto
{
    public List<CartItemDto> Items { get; set; } = new();
    public int TotalQuantity => Items.Sum(i => i.Quantity);
    public decimal Subtotal => Items.Sum(i => i.LineTotal);
    public decimal TaxRate { get; set; } = 0.08m; // 8% tax
    public decimal TaxAmount => Math.Round(Subtotal * TaxRate, 2);
    public decimal FreeShippingThreshold { get; set; } = 40.00m;
    public decimal ShippingFee => (Subtotal >= FreeShippingThreshold || Items.Count == 0) ? 0.00m : 4.50m;
    public bool ComplimentaryBookmark { get; set; } = true;
    public string? VoucherCode { get; set; }
    public decimal DiscountAmount { get; set; } = 0.00m;
    public decimal GrandTotal => Math.Max(0, Subtotal + TaxAmount + ShippingFee - DiscountAmount);
}
