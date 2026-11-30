using Bookito.BLL.DTOs;

namespace Bookito.BLL.Services.Interfaces;

public interface IPaymentService
{
    bool IsRealStripeConfigured { get; }
    Task<StripeCheckoutResultDto> CreateCheckoutSessionAsync(OrderDto order, string successUrl, string cancelUrl);
    Task<bool> VerifySessionPaymentStatusAsync(string sessionId);
    Task<WebhookProcessResult> ProcessWebhookAsync(string jsonPayload, string stripeSignature);
    Task<bool> ConfirmOrderPaymentManuallyAsync(int orderId, string transactionId, string method = "Stripe-Mock");
}
