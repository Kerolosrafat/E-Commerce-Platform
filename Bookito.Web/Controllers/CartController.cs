using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Bookito.BLL.DTOs;
using Bookito.BLL.Services.Interfaces;
using Bookito.Web.ViewModels;

namespace Bookito.Web.Controllers;

public class CartController : Controller
{
    private readonly ICartService _cartService;
    private readonly ICatalogService _catalogService;

    public CartController(ICartService cartService, ICatalogService catalogService)
    {
        _cartService = cartService;
        _catalogService = catalogService;
    }

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    [HttpGet]
    [Route("Cart")]
    [Route("Bag")]
    public async Task<IActionResult> Index()
    {
        var cart = await _cartService.GetCartAsync(CurrentUserId, HttpContext.Session);
        
        var cartProductIds = cart.Items.Select(i => i.ProductId).ToList();
        var allProducts = await _catalogService.GetProductsAsync(new CatalogFilterParams { PageSize = 8 });
        var recommendations = allProducts.Items.Where(p => !cartProductIds.Contains(p.ProductId)).Take(3).ToList();

        var viewModel = new CartViewModel
        {
            Cart = cart,
            Recommendations = recommendations
        };

        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> AddToCart(int productId, int quantity = 1, string? returnUrl = null)
    {
        try
        {
            var cart = await _cartService.AddItemAsync(CurrentUserId, HttpContext.Session, productId, quantity);
            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest" || Request.Headers.Accept.ToString().Contains("application/json"))
            {
                return Json(new CartAjaxResponse
                {
                    Success = true,
                    Message = "Folio added to your archival bag.",
                    CartCount = cart.TotalQuantity,
                    Subtotal = cart.Subtotal,
                    TaxAmount = cart.TaxAmount,
                    ShippingFee = cart.ShippingFee,
                    DiscountAmount = cart.DiscountAmount,
                    GrandTotal = cart.GrandTotal,
                    ItemQuantity = item?.Quantity ?? quantity,
                    StockAvailable = item?.StockAvailable ?? 0
                });
            }

            TempData["SuccessMessage"] = "Folio added to your bag.";
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest" || Request.Headers.Accept.ToString().Contains("application/json"))
            {
                return Json(new CartAjaxResponse
                {
                    Success = false,
                    Message = ex.Message
                });
            }

            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    public async Task<IActionResult> UpdateQuantity([FromBody] CartUpdateAjaxRequest request)
    {
        try
        {
            var cart = await _cartService.UpdateQuantityAsync(CurrentUserId, HttpContext.Session, request.ProductId, request.Quantity);
            var updatedItem = cart.Items.FirstOrDefault(i => i.ProductId == request.ProductId);

            return Json(new CartAjaxResponse
            {
                Success = true,
                Message = "Shopping bag updated.",
                CartCount = cart.TotalQuantity,
                Subtotal = cart.Subtotal,
                TaxAmount = cart.TaxAmount,
                ShippingFee = cart.ShippingFee,
                DiscountAmount = cart.DiscountAmount,
                GrandTotal = cart.GrandTotal,
                LineTotal = updatedItem?.LineTotal ?? 0,
                ItemQuantity = updatedItem?.Quantity ?? request.Quantity,
                StockAvailable = updatedItem?.StockAvailable ?? 0
            });
        }
        catch (Exception ex)
        {
            var currentCart = await _cartService.GetCartAsync(CurrentUserId, HttpContext.Session);
            var currentItem = currentCart.Items.FirstOrDefault(i => i.ProductId == request.ProductId);
            return Json(new CartAjaxResponse
            {
                Success = false,
                Message = ex.Message,
                CartCount = currentCart.TotalQuantity,
                Subtotal = currentCart.Subtotal,
                ItemQuantity = currentItem?.Quantity ?? 1,
                StockAvailable = currentItem?.StockAvailable ?? 0,
                LineTotal = currentItem?.LineTotal ?? 0
            });
        }
    }

    [HttpPost]
    public async Task<IActionResult> RemoveItem(int productId)
    {
        try
        {
            var cart = await _cartService.RemoveItemAsync(CurrentUserId, HttpContext.Session, productId);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new CartAjaxResponse
                {
                    Success = true,
                    Message = "Folio removed from bag.",
                    CartCount = cart.TotalQuantity,
                    Subtotal = cart.Subtotal,
                    TaxAmount = cart.TaxAmount,
                    ShippingFee = cart.ShippingFee,
                    DiscountAmount = cart.DiscountAmount,
                    GrandTotal = cart.GrandTotal
                });
            }

            TempData["SuccessMessage"] = "Folio removed from bag.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new CartAjaxResponse
                {
                    Success = false,
                    Message = ex.Message
                });
            }

            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    public async Task<IActionResult> ToggleBookmark(bool enabled)
    {
        var cart = await _cartService.ToggleBookmarkAsync(CurrentUserId, HttpContext.Session, enabled);
        return Json(new CartAjaxResponse
        {
            Success = true,
            ComplimentaryBookmark = cart.ComplimentaryBookmark,
            GrandTotal = cart.GrandTotal,
            Message = enabled ? "Embossed bookmark included." : "Embossed bookmark removed."
        });
    }

    [HttpPost]
    public async Task<IActionResult> ApplyVoucher(string voucherCode)
    {
        var cart = await _cartService.ApplyVoucherAsync(CurrentUserId, HttpContext.Session, voucherCode);
        return Json(new CartAjaxResponse
        {
            Success = true,
            DiscountAmount = cart.DiscountAmount,
            GrandTotal = cart.GrandTotal,
            Subtotal = cart.Subtotal,
            Message = cart.DiscountAmount > 0 ? $"Voucher applied! Saved £{cart.DiscountAmount:F2}." : "Invalid voucher code."
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Clear()
    {
        await _cartService.ClearCartAsync(CurrentUserId, HttpContext.Session);
        TempData["SuccessMessage"] = "Shopping bag cleared.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> GetCartCount()
    {
        var cart = await _cartService.GetCartAsync(CurrentUserId, HttpContext.Session);
        return Json(new
        {
            count = cart.TotalQuantity,
            subtotal = $"£{cart.Subtotal:F2}"
        });
    }
}
