namespace Bookito.BLL.DTOs;

public class StripeSettings
{
    public string PublishableKey { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public string WebhookSecret { get; set; } = string.Empty;
    public string Currency { get; set; } = "gbp"; // UK Pounds / USD
}

public class StripeCheckoutResultDto
{
    public bool Success { get; set; }
    public string? SessionId { get; set; }
    public string? SessionUrl { get; set; }
    public string? ErrorMessage { get; set; }
}

public class WebhookProcessResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? EventId { get; set; }
    public string? EventType { get; set; }
}
