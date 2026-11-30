namespace Bookito.Domain.Enums;

public static class OrderStatus
{
    public const string Pending = "Pending";
    public const string PaidProcessing = "PaidProcessing";
    public const string Cancelled = "Cancelled";
    public const string Shipped = "Shipped";
    public const string Delivered = "Delivered";
}

public static class DeliveryStatus
{
    public const string Pending = "Pending";
    public const string Shipped = "Shipped";
    public const string Delivered = "Delivered";
    public const string Cancelled = "Cancelled";
}
