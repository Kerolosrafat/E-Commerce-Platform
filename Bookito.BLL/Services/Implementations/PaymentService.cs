using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;
using Bookito.BLL.DTOs;
using Bookito.BLL.Services.Interfaces;
using Bookito.DAL.Repositories;
using Bookito.Domain.Entities;
using Bookito.Domain.Enums;

namespace Bookito.BLL.Services.Implementations;

public class PaymentService : IPaymentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly StripeSettings _stripeSettings;
    private readonly ILogger<PaymentService> _logger;

    public bool IsRealStripeConfigured =>
        !string.IsNullOrWhiteSpace(_stripeSettings.SecretKey) &&
        !string.IsNullOrWhiteSpace(_stripeSettings.PublishableKey) &&
        !_stripeSettings.SecretKey.Contains("placeholder", StringComparison.OrdinalIgnoreCase) &&
        !_stripeSettings.PublishableKey.Contains("placeholder", StringComparison.OrdinalIgnoreCase) &&
        (_stripeSettings.SecretKey.StartsWith("sk_test_") || _stripeSettings.SecretKey.StartsWith("sk_live_")) &&
        (_stripeSettings.PublishableKey.StartsWith("pk_test_") || _stripeSettings.PublishableKey.StartsWith("pk_live_"));

    public PaymentService(
        IUnitOfWork unitOfWork,
        IOptions<StripeSettings> stripeOptions,
        ILogger<PaymentService> logger)
    {
        _unitOfWork = unitOfWork;
        _stripeSettings = stripeOptions.Value;
        _logger = logger;

        if (IsRealStripeConfigured)
        {
            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
            _logger.LogInformation("[Stripe] Configured with key prefix: {Prefix}...", _stripeSettings.SecretKey[..7]);
        }
    }

    public async Task<StripeCheckoutResultDto> CreateCheckoutSessionAsync(OrderDto order, string successUrl, string cancelUrl)
    {
        var separator = successUrl.Contains('?') ? "&" : "?";

        // If Stripe secret key is not set or placeholder, return a mock fallback session for local dev
        if (!IsRealStripeConfigured)
        {
            var mockSessionId = $"mock_cs_{Guid.NewGuid():N}";
            
            _logger.LogWarning("[Stripe MOCK Mode Active] Valid Stripe API keys (sk_test_... and pk_test_...) are not configured in appsettings.json or user-secrets. Generating local mock checkout session for Order #{OrderId}. To enable real Visa/Mastercard/3DS card entry, configure 'StripeSettings:SecretKey' and 'StripeSettings:PublishableKey'.", order.OrderId);

            // Save mock session ID to order
            var dbOrder = await _unitOfWork.Orders.GetByIdAsync(order.OrderId);
            if (dbOrder != null)
            {
                dbOrder.StripeSessionId = mockSessionId;
                await _unitOfWork.SaveChangesAsync();
            }

            return new StripeCheckoutResultDto
            {
                Success = true,
                SessionId = mockSessionId,
                SessionUrl = $"{successUrl}{separator}session_id={mockSessionId}"
            };
        }

        try
        {
            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
            var lineItems = new List<SessionLineItemOptions>();

            foreach (var item in order.Items)
            {
                lineItems.Add(new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmountDecimal = item.UnitPrice * 100, // Stripe expects amounts in cents/pence
                        Currency = _stripeSettings.Currency.ToLower(),
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.ProductName,
                            Description = $"Bookito Folio: {item.Author} ({item.BindingFormat})"
                        }
                    },
                    Quantity = item.Quantity
                });
            }

            // If there is difference for tax/shipping between items sum and order TotalPrice
            var itemsSum = order.Items.Sum(i => i.UnitPrice * i.Quantity);
            var extraCharges = order.TotalPrice - itemsSum;
            if (extraCharges > 0)
            {
                lineItems.Add(new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmountDecimal = extraCharges * 100,
                        Currency = _stripeSettings.Currency.ToLower(),
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = "Archival Courier & Handling",
                            Description = order.ShippingMethod
                        }
                    },
                    Quantity = 1
                });
            }

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = lineItems,
                Mode = "payment",
                SuccessUrl = $"{successUrl}{separator}session_id={{CHECKOUT_SESSION_ID}}",
                CancelUrl = cancelUrl,
                CustomerEmail = order.CustomerEmail,
                ClientReferenceId = order.OrderId.ToString(),
                Metadata = new Dictionary<string, string>
                {
                    { "OrderId", order.OrderId.ToString() },
                    { "UserId", order.UserId }
                }
            };

            var service = new SessionService();
            var session = await service.CreateAsync(options);

            // Update order with Stripe Session Id
            var existingOrder = await _unitOfWork.Orders.GetByIdAsync(order.OrderId);
            if (existingOrder != null)
            {
                existingOrder.StripeSessionId = session.Id;
                await _unitOfWork.SaveChangesAsync();
            }

            _logger.LogInformation("Created real Stripe Checkout Session {SessionId} for Order #{OrderId}. Redirecting to {SessionUrl}", session.Id, order.OrderId, session.Url);

            return new StripeCheckoutResultDto
            {
                Success = true,
                SessionId = session.Id,
                SessionUrl = session.Url
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create Stripe Checkout Session for Order #{OrderId}", order.OrderId);
            return new StripeCheckoutResultDto
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }

    public async Task<bool> VerifySessionPaymentStatusAsync(string sessionId)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
        {
            return false;
        }

        if (sessionId.StartsWith("mock_cs_"))
        {
            return true;
        }

        if (!IsRealStripeConfigured)
        {
            return false;
        }

        try
        {
            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
            var service = new SessionService();
            var session = await service.GetAsync(sessionId);
            var isPaid = session != null && string.Equals(session.PaymentStatus, "paid", StringComparison.OrdinalIgnoreCase);

            _logger.LogInformation("Stripe Session {SessionId} verification: PaymentStatus = '{PaymentStatus}', IsPaid = {IsPaid}",
                sessionId, session?.PaymentStatus, isPaid);

            return isPaid;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to verify Stripe Session {SessionId} payment status.", sessionId);
            return false;
        }
    }

    public async Task<WebhookProcessResult> ProcessWebhookAsync(string jsonPayload, string stripeSignature)
    {
        Event? stripeEvent = null;

        try
        {
            if (string.IsNullOrWhiteSpace(_stripeSettings.WebhookSecret))
            {
                // In local dev without secret, parse directly without signature validation
                stripeEvent = EventUtility.ParseEvent(jsonPayload, throwOnApiVersionMismatch: false);
            }
            else
            {
                stripeEvent = EventUtility.ConstructEvent(jsonPayload, stripeSignature, _stripeSettings.WebhookSecret);
            }
        }
        catch (Exception ex)
        {
            // Fallback for mock/test JSON payloads
            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(jsonPayload);
                if (doc.RootElement.TryGetProperty("id", out var idElem))
                {
                    var eventId = idElem.GetString() ?? string.Empty;
                    var eventType = doc.RootElement.TryGetProperty("type", out var typeElem) ? typeElem.GetString() ?? string.Empty : string.Empty;
                    
                    stripeEvent = new Event
                    {
                        Id = eventId,
                        Type = eventType
                    };
                }
            }
            catch
            {
                // Ignore fallback parsing errors
            }

            if (stripeEvent == null)
            {
                _logger.LogError(ex, "Stripe Webhook Signature Verification failed.");
                return new WebhookProcessResult
                {
                    Success = false,
                    Message = $"Signature verification failed: {ex.Message}"
                };
            }
        }

        // Idempotency Check: if event was already processed, return early to prevent duplicate processing
        var alreadyProcessed = await _unitOfWork.WebhookEvents.AnyAsync(w => w.EventId == stripeEvent.Id);
        if (alreadyProcessed)
        {
            _logger.LogInformation("Stripe event {EventId} has already been processed. Skipping.", stripeEvent.Id);
            return new WebhookProcessResult
            {
                Success = true,
                EventId = stripeEvent.Id,
                EventType = stripeEvent.Type,
                Message = "Event already processed (Idempotent replay)."
            };
        }

        try
        {
            if (stripeEvent.Type == Events.CheckoutSessionCompleted)
            {
                if (stripeEvent.Data.Object is Session session)
                {
                    await HandleCheckoutSessionCompletedAsync(session);
                }
            }
            else if (stripeEvent.Type == Events.PaymentIntentPaymentFailed)
            {
                if (stripeEvent.Data.Object is PaymentIntent paymentIntent)
                {
                    await HandlePaymentIntentFailedAsync(paymentIntent);
                }
            }

            // Record event processed for idempotency
            await _unitOfWork.WebhookEvents.AddAsync(new WebhookEventRecord
            {
                EventId = stripeEvent.Id,
                EventType = stripeEvent.Type,
                ProcessedAt = DateTime.UtcNow,
                Details = $"Successfully processed {stripeEvent.Type}"
            });

            await _unitOfWork.SaveChangesAsync();

            return new WebhookProcessResult
            {
                Success = true,
                EventId = stripeEvent.Id,
                EventType = stripeEvent.Type,
                Message = "Webhook event handled successfully."
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing Stripe event {EventId} of type {EventType}", stripeEvent.Id, stripeEvent.Type);
            return new WebhookProcessResult
            {
                Success = false,
                EventId = stripeEvent.Id,
                EventType = stripeEvent.Type,
                Message = ex.Message
            };
        }
    }

    public async Task<bool> ConfirmOrderPaymentManuallyAsync(int orderId, string transactionId, string method = "Stripe-Mock")
    {
        var order = await _unitOfWork.Orders.Query()
            .Include(o => o.OrderDetails)
            .Include(o => o.Delivery)
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

        if (order == null) return false;
        if (order.OrderStatus == OrderStatus.PaidProcessing) return true; // Already paid

        using var transaction = await _unitOfWork.BeginTransactionAsync();
        try
        {
            // 1. Update Order status
            order.OrderStatus = OrderStatus.PaidProcessing;
            order.StripePaymentIntentId = transactionId;

            // 2. Safely deduct inventory stock
            foreach (var detail in order.OrderDetails)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(detail.ProductId);
                if (product != null)
                {
                    product.Quantity = Math.Max(0, product.Quantity - detail.Quantity);
                }
                detail.Status = "Confirmed";
            }

            // 3. Create or update Payment record
            var payment = new Payment
            {
                OrderId = order.OrderId,
                Method = method,
                Amount = order.TotalPrice,
                PaymentDate = DateTime.UtcNow,
                TransactionId = transactionId,
                Status = "Succeeded"
            };
            await _unitOfWork.Payments.AddAsync(payment);

            // 4. Create Delivery record if not exists
            if (order.Delivery == null)
            {
                var delivery = new Delivery
                {
                    OrderId = order.OrderId,
                    DeliveryAddress = order.ShippingAddress ?? "Standard Address",
                    DeliveryStatus = DeliveryStatus.Pending,
                    TrackingNumber = $"BK-{DateTime.UtcNow:yyyyMMdd}-{order.OrderId:D5}",
                    CreatedAt = DateTime.UtcNow
                };
                await _unitOfWork.Deliveries.AddAsync(delivery);
            }

            // 5. Clear User's Cart
            var userCart = await _unitOfWork.Carts.Query()
                .Include(c => c.CartDetails)
                .FirstOrDefaultAsync(c => c.UserId == order.UserId);

            if (userCart != null && userCart.CartDetails.Any())
            {
                _unitOfWork.CartDetails.RemoveRange(userCart.CartDetails);
            }

            await _unitOfWork.CommitTransactionAsync();
            _logger.LogInformation("Order #{OrderId} confirmed successfully with transaction {TxId}", orderId, transactionId);
            return true;
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            _logger.LogError(ex, "Transaction failed confirming payment for Order #{OrderId}", orderId);
            throw;
        }
    }

    private async Task HandleCheckoutSessionCompletedAsync(Session session)
    {
        int orderId = 0;
        if (session.Metadata != null && session.Metadata.TryGetValue("OrderId", out var orderIdStr))
        {
            int.TryParse(orderIdStr, out orderId);
        }

        if (orderId == 0 && !string.IsNullOrWhiteSpace(session.ClientReferenceId))
        {
            int.TryParse(session.ClientReferenceId, out orderId);
        }

        if (orderId == 0)
        {
            var existing = await _unitOfWork.Orders.Query()
                .FirstOrDefaultAsync(o => o.StripeSessionId == session.Id);
            if (existing != null) orderId = existing.OrderId;
        }

        if (orderId > 0)
        {
            var paymentIntentId = session.PaymentIntentId ?? session.Id;
            await ConfirmOrderPaymentManuallyAsync(orderId, paymentIntentId, "Stripe-Card");
        }
    }

    private async Task HandlePaymentIntentFailedAsync(PaymentIntent paymentIntent)
    {
        string? orderIdStr = null;
        if (paymentIntent.Metadata != null)
        {
            paymentIntent.Metadata.TryGetValue("OrderId", out orderIdStr);
        }

        if (int.TryParse(orderIdStr, out int orderId))
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order != null && order.OrderStatus == OrderStatus.Pending)
            {
                order.OrderStatus = OrderStatus.Cancelled;
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}
