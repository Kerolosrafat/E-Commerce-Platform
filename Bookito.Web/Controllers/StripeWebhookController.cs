using Microsoft.AspNetCore.Mvc;
using Bookito.BLL.Services.Interfaces;

namespace Bookito.Web.Controllers;

[ApiController]
[Route("api/webhook/stripe")]
public class StripeWebhookController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly ILogger<StripeWebhookController> _logger;

    public StripeWebhookController(IPaymentService paymentService, ILogger<StripeWebhookController> logger)
    {
        _paymentService = paymentService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> HandleWebhook()
    {
        string json;
        using (var reader = new StreamReader(HttpContext.Request.Body))
        {
            json = await reader.ReadToEndAsync();
        }

        var stripeSignature = Request.Headers["Stripe-Signature"].ToString();

        _logger.LogInformation("Received Stripe Webhook. Payload length: {Length} bytes", json.Length);

        var result = await _paymentService.ProcessWebhookAsync(json, stripeSignature);

        if (!result.Success)
        {
            _logger.LogWarning("Stripe Webhook processing error: {Message}", result.Message);
            return BadRequest(new { error = result.Message });
        }

        return Ok(new { status = "success", message = result.Message, eventId = result.EventId });
    }
}
