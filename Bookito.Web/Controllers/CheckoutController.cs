using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Bookito.BLL.DTOs;
using Bookito.BLL.Services.Interfaces;
using Bookito.Domain.Entities;
using Bookito.Domain.Enums;
using Bookito.Web.ViewModels;

namespace Bookito.Web.Controllers;

[Authorize]
public class CheckoutController : Controller
{
    private readonly ICartService _cartService;
    private readonly IOrderService _orderService;
    private readonly IPaymentService _paymentService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly StripeSettings _stripeSettings;

    public CheckoutController(
        ICartService cartService,
        IOrderService orderService,
        IPaymentService paymentService,
        UserManager<ApplicationUser> userManager,
        IOptions<StripeSettings> stripeOptions)
    {
        _cartService = cartService;
        _orderService = orderService;
        _paymentService = paymentService;
        _userManager = userManager;
        _stripeSettings = stripeOptions.Value;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    [Route("Checkout")]
    [Route("Checkout/Index")]
    public async Task<IActionResult> Index()
    {
        var cart = await _cartService.GetCartAsync(CurrentUserId, HttpContext.Session);
        if (cart.Items.Count == 0)
        {
            TempData["ErrorMessage"] = "Your archival shopping bag is empty. Please select folios before checking out.";
            return RedirectToAction("Index", "Cart");
        }

        var user = await _userManager.FindByIdAsync(CurrentUserId);

        var viewModel = new CheckoutViewModel
        {
            Cart = cart,
            CustomerName = user != null ? $"{user.FName} {user.LName}".Trim() : string.Empty,
            CustomerEmail = user?.Email ?? string.Empty,
            CustomerPhone = user?.PhoneNumber ?? string.Empty,
            ShippingAddress = user?.Address ?? string.Empty,
            ComplimentaryBookmark = cart.ComplimentaryBookmark,
            StripePublishableKey = _stripeSettings.PublishableKey
        };

        return View(viewModel);
    }

    [HttpPost]
    [Route("Checkout/ProcessCheckout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProcessCheckout(CheckoutViewModel model)
    {
        var cart = await _cartService.GetCartAsync(CurrentUserId, HttpContext.Session);
        if (cart.Items.Count == 0)
        {
            TempData["ErrorMessage"] = "Your archival shopping bag is empty.";
            return RedirectToAction("Index", "Cart");
        }

        if (!ModelState.IsValid)
        {
            model.Cart = cart;
            model.StripePublishableKey = _stripeSettings.PublishableKey;
            return View("Index", model);
        }

        try
        {
            // 1. Create Order in Pending state
            var checkoutDto = new CheckoutRequestDto
            {
                CustomerName = model.CustomerName,
                CustomerEmail = model.CustomerEmail,
                CustomerPhone = model.CustomerPhone,
                ShippingAddress = model.ShippingAddress,
                ShippingMethod = model.ShippingMethod,
                ComplimentaryBookmark = model.ComplimentaryBookmark,
                OrderNotes = model.OrderNotes
            };

            var order = await _orderService.CreateOrderFromCartAsync(CurrentUserId, checkoutDto, cart);

            // 2. Build Callback URLs
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var successUrl = $"{baseUrl}/Checkout/Success?orderId={order.OrderId}";
            var cancelUrl = $"{baseUrl}/Checkout/Cancel?orderId={order.OrderId}";

            // 3. Create Stripe Checkout Session
            var stripeResult = await _paymentService.CreateCheckoutSessionAsync(order, successUrl, cancelUrl);

            if (!stripeResult.Success || string.IsNullOrEmpty(stripeResult.SessionUrl))
            {
                TempData["ErrorMessage"] = $"Payment authorization failed: {stripeResult.ErrorMessage ?? "Unknown gateway error"}";
                return RedirectToAction("Index", "Cart");
            }

            // Redirect patron to Stripe Checkout
            return Redirect(stripeResult.SessionUrl);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Checkout error: {ex.Message}";
            model.Cart = cart;
            model.StripePublishableKey = _stripeSettings.PublishableKey;
            return View("Index", model);
        }
    }

    [HttpGet]
    [Route("Checkout/Success")]
    public async Task<IActionResult> Success(int orderId, string? session_id)
    {
        OrderDto? order = null;
        if (orderId > 0)
        {
            order = await _orderService.GetOrderByIdAsync(orderId, CurrentUserId);
        }

        if (order == null && !string.IsNullOrWhiteSpace(session_id))
        {
            order = await _orderService.GetOrderByStripeSessionIdAsync(session_id);
            if (order != null && order.UserId != CurrentUserId && !User.IsInRole(AppRoles.Admin))
            {
                order = null;
            }
        }

        if (order == null)
        {
            return NotFound();
        }

        // If a real Stripe session is used, verify that Stripe actually received payment ("paid")
        if (!string.IsNullOrWhiteSpace(session_id) && !session_id.StartsWith("mock_cs_") && _paymentService.IsRealStripeConfigured)
        {
            var isPaid = await _paymentService.VerifySessionPaymentStatusAsync(session_id);
            if (!isPaid)
            {
                TempData["ErrorMessage"] = "Payment has not been authorized or completed by Stripe. Please try again.";
                return RedirectToAction("Cancel", new { orderId = order.OrderId });
            }
        }

        if (order.OrderStatus == OrderStatus.Pending)
        {
            var txId = session_id ?? $"tx_{Guid.NewGuid():N}";
            var method = (session_id != null && session_id.StartsWith("mock_cs_")) ? "Stripe-Mock" : "Stripe-Card";
            await _paymentService.ConfirmOrderPaymentManuallyAsync(order.OrderId, txId, method);
            order = await _orderService.GetOrderByIdAsync(order.OrderId, CurrentUserId);
        }

        await _cartService.ClearCartAsync(CurrentUserId, HttpContext.Session);

        var viewModel = new OrderConfirmationViewModel
        {
            Order = order!,
            IsNewlyPaid = true
        };

        return View(viewModel);
    }

    [HttpGet]
    [Route("Checkout/Cancel")]
    public async Task<IActionResult> Cancel(int orderId)
    {
        var order = await _orderService.GetOrderByIdAsync(orderId, CurrentUserId);
        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }
}
