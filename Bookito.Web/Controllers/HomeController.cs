using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Bookito.BLL.DTOs;
using Bookito.BLL.Services.Interfaces;
using Bookito.Web.Models;
using Bookito.Web.ViewModels;

namespace Bookito.Web.Controllers;

public class HomeController : Controller
{
    private readonly ICatalogService _catalogService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(ICatalogService catalogService, ILogger<HomeController> logger)
    {
        _catalogService = catalogService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _catalogService.GetCategoriesAsync();
        var allBooksResult = await _catalogService.GetProductsAsync(new CatalogFilterParams { PageSize = 50 });
        var allBooks = allBooksResult.Items;

        var bestsellers = allBooks.Where(b => b.Badge.Contains("Bestseller") || b.Badge.Contains("Staff") || b.Rating >= 4.9).Take(6).ToList();
        if (!bestsellers.Any()) bestsellers = allBooks.Take(6).ToList();

        var recommendations = allBooks.Where(b => !bestsellers.Any(bs => bs.ProductId == b.ProductId)).Take(6).ToList();
        var signedEditions = allBooks.Where(b => b.IsSignedCopy).ToList();

        var heroBook = allBooks.FirstOrDefault(b => b.ProductName == "Rich Dad Poor Dad") ?? allBooks.FirstOrDefault();

        var viewModel = new HomeIndexViewModel
        {
            Categories = categories,
            AutumnBestsellers = bestsellers,
            Recommendations = recommendations,
            SignedEditions = signedEditions,
            HeroFeaturedBook = heroBook
        };

        return View(viewModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
