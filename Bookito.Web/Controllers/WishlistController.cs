using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Bookito.BLL.DTOs;
using Bookito.BLL.Services.Interfaces;
using Bookito.Web.ViewModels;

namespace Bookito.Web.Controllers;

public class WishlistController : Controller
{
    private readonly IWishlistService _wishlistService;
    private readonly ICartService _cartService;
    private readonly ICatalogService _catalogService;

    public WishlistController(
        IWishlistService wishlistService,
        ICartService cartService,
        ICatalogService catalogService)
    {
        _wishlistService = wishlistService;
        _cartService = cartService;
        _catalogService = catalogService;
    }

    [HttpGet]
    [Route("Wishlist")]
    [Route("Saved")]
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var wishlist = await _wishlistService.GetWishlistAsync(userId, HttpContext.Session);

        var savedProductIds = wishlist.Items.Select(i => i.ProductId).ToList();
        var allProducts = await _catalogService.GetProductsAsync(new CatalogFilterParams { PageSize = 12 });
        var recommendations = allProducts.Items.Where(p => !savedProductIds.Contains(p.ProductId)).Take(4).ToList();

        var viewModel = new WishlistViewModel
        {
            Wishlist = wishlist,
            Recommendations = recommendations
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, string? notes = null, string? returnUrl = null)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        await _wishlistService.AddItemAsync(userId, HttpContext.Session, productId, notes);

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ToggleAjax(int productId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var isCurrentlyIn = await _wishlistService.IsItemInWishlistAsync(userId, HttpContext.Session, productId);

        WishlistSummaryDto summary;
        bool nowInWishlist;

        if (isCurrentlyIn)
        {
            summary = await _wishlistService.RemoveItemAsync(userId, HttpContext.Session, productId);
            nowInWishlist = false;
        }
        else
        {
            summary = await _wishlistService.AddItemAsync(userId, HttpContext.Session, productId);
            nowInWishlist = true;
        }

        return Json(new WishlistAjaxResponse
        {
            Success = true,
            IsInWishlist = nowInWishlist,
            WishlistCount = summary.TotalItems,
            Message = nowInWishlist ? "Saved to your reading sanctum." : "Removed from your reading sanctum."
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int productId, string? returnUrl = null)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        await _wishlistService.RemoveItemAsync(userId, HttpContext.Session, productId);

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MoveToCart(int productId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        await _wishlistService.MoveToCartAsync(userId, HttpContext.Session, productId, _cartService);
        TempData["SuccessMessage"] = "Folio moved to your shopping bag.";
        return RedirectToAction("Index", "Cart");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MoveAllToCart()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        await _wishlistService.MoveAllToCartAsync(userId, HttpContext.Session, _cartService);
        TempData["SuccessMessage"] = "All in-stock saved folios transferred to your shopping bag.";
        return RedirectToAction("Index", "Cart");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Clear()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        await _wishlistService.ClearWishlistAsync(userId, HttpContext.Session);
        TempData["SuccessMessage"] = "Reading sanctum cleared.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> GetWishlistCount()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var wishlist = await _wishlistService.GetWishlistAsync(userId, HttpContext.Session);
        return Json(new { count = wishlist.TotalItems });
    }

    [HttpGet]
    public async Task<IActionResult> GetWishlistedProductIds()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var wishlist = await _wishlistService.GetWishlistAsync(userId, HttpContext.Session);
        return Json(new { productIds = wishlist.Items.Select(i => i.ProductId).ToList() });
    }
}
