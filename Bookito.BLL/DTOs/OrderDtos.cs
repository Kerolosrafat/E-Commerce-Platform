namespace Bookito.BLL.DTOs;

public class CheckoutRequestDto
{
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string ShippingAddress { get; set; } = string.Empty;
    public string ShippingMethod { get; set; } = "Archival Courier Express (Tracked)";
    public bool ComplimentaryBookmark { get; set; } = true;
    public string? OrderNotes { get; set; }
}

public class OrderItemDto
{
    public int OrderDetailId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string BindingFormat { get; set; } = string.Empty;
    public string ImageURL { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
    public string Status { get; set; } = string.Empty;
}

public class OrderDto
{
    public int OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string ShippingAddress { get; set; } = string.Empty;
    public string ShippingMethod { get; set; } = "Archival Courier Express (Tracked)";
    public bool ComplimentaryBookmark { get; set; } = true;
    public string? OrderNotes { get; set; }
    public decimal TotalPrice { get; set; }
    public string OrderStatus { get; set; } = string.Empty;
    public string? StripeSessionId { get; set; }
    public string? StripePaymentIntentId { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
    public DeliveryDto? Delivery { get; set; }
    public PaymentDto? Payment { get; set; }
}

public class PaymentDto
{
    public int PaymentId { get; set; }
    public string Method { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string? TransactionId { get; set; }
    public string Status { get; set; } = string.Empty;
}
