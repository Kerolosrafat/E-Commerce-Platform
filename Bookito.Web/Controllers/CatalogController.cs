using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Bookito.BLL.DTOs;
using Bookito.BLL.Services.Interfaces;
using Bookito.Web.ViewModels;

namespace Bookito.Web.Controllers;

public class CatalogController : Controller
{
    private readonly ICatalogService _catalogService;
    private readonly IWishlistService _wishlistService;

    public CatalogController(ICatalogService catalogService, IWishlistService wishlistService)
    {
        _catalogService = catalogService;
        _wishlistService = wishlistService;
    }

    [HttpGet]
    [Route("Catalog")]
    [Route("Books")]
    [Route("Catalog/Index")]
    public async Task<IActionResult> Index([FromQuery] CatalogFilterParams filterParams)
    {
        var categories = await _catalogService.GetCategoriesAsync();

        string? activeGenreName = null;
        if (filterParams.CategoryId.HasValue && filterParams.CategoryId.Value > 0)
        {
            var match = categories.FirstOrDefault(c => c.CategoryId == filterParams.CategoryId.Value);
            activeGenreName = match?.CategoryName;
            if (string.IsNullOrEmpty(filterParams.CategorySlug))
            {
                filterParams.CategorySlug = match?.Slug;
            }
        }
        else if (!string.IsNullOrWhiteSpace(filterParams.CategorySlug))
        {
            var match = categories.FirstOrDefault(c => string.Equals(c.Slug, filterParams.CategorySlug, StringComparison.OrdinalIgnoreCase));
            activeGenreName = match?.CategoryName;
            if (match != null)
            {
                filterParams.CategoryId = match.CategoryId;
            }
        }

        var result = await _catalogService.GetProductsAsync(filterParams);

        var viewModel = new CatalogIndexViewModel
        {
            Products = result,
            Categories = categories,
            FilterParams = filterParams,
            ActiveGenreName = activeGenreName
        };

        return View(viewModel);
    }

    [HttpGet]
    [Route("Catalog/Details/{id:int}")]
    [Route("Books/Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var product = await _catalogService.GetProductByIdAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        var related = await _catalogService.GetRelatedProductsAsync(product.CategoryId, product.ProductId, 4);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var isInWishlist = await _wishlistService.IsItemInWishlistAsync(userId, HttpContext.Session, id);

        var viewModel = new ProductDetailsViewModel
        {
            Product = product,
            RelatedProducts = related,
            IsInWishlist = isInWishlist
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> LiveSearch([FromQuery] string? term)
    {
        if (string.IsNullOrWhiteSpace(term) || term.Length < 2)
        {
            return Json(new List<object>());
        }

        var result = await _catalogService.GetProductsAsync(new CatalogFilterParams
        {
            Search = term,
            Page = 1,
            PageSize = 6
        });

        var simplified = result.Items.Select(p => new
        {
            id = p.ProductId,
            name = p.ProductName,
            author = p.Author,
            binding = p.BindingFormat,
            price = $"£{p.Price:F2}",
            imageUrl = p.ImageURL,
            category = p.CategoryName,
            inStock = p.InStock
        });

        return Json(simplified);
    }
}
