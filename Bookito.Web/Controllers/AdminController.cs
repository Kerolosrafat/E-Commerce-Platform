using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Bookito.BLL.DTOs;
using Bookito.BLL.Services.Interfaces;
using Bookito.DAL.Repositories;
using Bookito.Domain.Entities;
using Bookito.Domain.Enums;
using Bookito.Web.ViewModels;

namespace Bookito.Web.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class AdminController : Controller
{
    private readonly ICatalogService _catalogService;
    private readonly IOrderService _orderService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IWebHostEnvironment _webHostEnvironment;

    public AdminController(
        ICatalogService catalogService,
        IOrderService orderService,
        IUnitOfWork unitOfWork,
        IWebHostEnvironment webHostEnvironment)
    {
        _catalogService = catalogService;
        _orderService = orderService;
        _unitOfWork = unitOfWork;
        _webHostEnvironment = webHostEnvironment;
    }

    public async Task<IActionResult> Index()
    {
        var allOrders = await _orderService.GetAllOrdersAsync();
        var allProducts = await _catalogService.GetProductsAsync(new CatalogFilterParams { PageSize = 1000 });

        var totalRevenue = allOrders
            .Where(o => o.OrderStatus == OrderStatus.PaidProcessing || o.OrderStatus == OrderStatus.Shipped || o.OrderStatus == OrderStatus.Delivered)
            .Sum(o => o.TotalPrice);

        var lowStock = allProducts.Items.Where(p => p.Quantity <= 10).ToList();

        var viewModel = new AdminDashboardViewModel
        {
            TotalRevenue = totalRevenue,
            TotalOrders = allOrders.Count,
            TotalProducts = allProducts.TotalItems,
            LowStockProductsCount = lowStock.Count,
            RecentOrders = allOrders.Take(8).ToList(),
            LowStockProducts = lowStock.Take(5).ToList()
        };

        return View(viewModel);
    }

    // ==========================================
    // BOOKS / FOLIOS MANAGEMENT (DATATABLES)
    // ==========================================
    public async Task<IActionResult> Products()
    {
        var products = await _catalogService.GetProductsAsync(new CatalogFilterParams { PageSize = 1000 });
        return View(products.Items);
    }

    [HttpGet]
    public async Task<IActionResult> CreateProduct()
    {
        var categories = await _catalogService.GetCategoriesAsync();
        var viewModel = new ProductFormViewModel
        {
            AvailableCategories = categories
        };
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProduct(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableCategories = await _catalogService.GetCategoriesAsync();
            return View(model);
        }

        string imagePath = "/images/books/the-secret-history.svg";

        if (model.ImageFile != null && model.ImageFile.Length > 0)
        {
            imagePath = await SaveImageFileAsync(model.ImageFile);
        }
        else if (!string.IsNullOrWhiteSpace(model.ImageURL))
        {
            imagePath = model.ImageURL;
        }

        var product = new Product
        {
            ProductName = model.ProductName.Trim(),
            Author = model.Author.Trim(),
            Translator = model.Translator?.Trim(),
            Publisher = model.Publisher.Trim(),
            BindingFormat = model.BindingFormat.Trim(),
            ISBN = model.ISBN.Trim(),
            Language = string.IsNullOrWhiteSpace(model.Language) ? "English" : model.Language.Trim(),
            PublicationYear = model.PublicationYear,
            Pages = model.Pages,
            Rating = model.Rating,
            Badge = model.Badge.Trim(),
            Description = model.Description.Trim(),
            EditorialQuote = model.EditorialQuote?.Trim(),
            ReaderReviewQuote = model.ReaderReviewQuote?.Trim(),
            IsSignedCopy = model.IsSignedCopy,
            IsFeatured = model.IsFeatured,
            Price = model.Price,
            Quantity = model.Quantity,
            CategoryId = model.CategoryId,
            ImageURL = imagePath
        };

        await _catalogService.CreateProductAsync(product);
        TempData["SuccessMessage"] = $"Folio '{product.ProductName}' created successfully!";
        return RedirectToAction(nameof(Products));
    }

    [HttpGet]
    public async Task<IActionResult> EditProduct(int id)
    {
        var product = await _catalogService.GetProductByIdAsync(id);
        if (product == null) return NotFound();

        var categories = await _catalogService.GetCategoriesAsync();

        var viewModel = new ProductFormViewModel
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Author = product.Author,
            Translator = product.Translator,
            Publisher = product.Publisher,
            BindingFormat = product.BindingFormat,
            ISBN = product.ISBN,
            Language = product.Language,
            PublicationYear = product.PublicationYear,
            Pages = product.Pages,
            Rating = product.Rating,
            Badge = product.Badge,
            Description = product.Description,
            EditorialQuote = product.EditorialQuote,
            ReaderReviewQuote = product.ReaderReviewQuote,
            IsSignedCopy = product.IsSignedCopy,
            IsFeatured = product.IsFeatured,
            Price = product.Price,
            Quantity = product.Quantity,
            CategoryId = product.CategoryId,
            ImageURL = product.ImageURL,
            AvailableCategories = categories
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProduct(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableCategories = await _catalogService.GetCategoriesAsync();
            return View(model);
        }

        var existing = await _unitOfWork.Products.GetByIdAsync(model.ProductId);
        if (existing == null) return NotFound();

        existing.ProductName = model.ProductName.Trim();
        existing.Author = model.Author.Trim();
        existing.Translator = model.Translator?.Trim();
        existing.Publisher = model.Publisher.Trim();
        existing.BindingFormat = model.BindingFormat.Trim();
        existing.ISBN = model.ISBN.Trim();
        existing.Language = string.IsNullOrWhiteSpace(model.Language) ? "English" : model.Language.Trim();
        existing.PublicationYear = model.PublicationYear;
        existing.Pages = model.Pages;
        existing.Rating = model.Rating;
        existing.Badge = model.Badge.Trim();
        existing.Description = model.Description.Trim();
        existing.EditorialQuote = model.EditorialQuote?.Trim();
        existing.ReaderReviewQuote = model.ReaderReviewQuote?.Trim();
        existing.IsSignedCopy = model.IsSignedCopy;
        existing.IsFeatured = model.IsFeatured;
        existing.Price = model.Price;
        existing.Quantity = model.Quantity;
        existing.CategoryId = model.CategoryId;

        if (model.ImageFile != null && model.ImageFile.Length > 0)
        {
            existing.ImageURL = await SaveImageFileAsync(model.ImageFile);
        }
        else if (!string.IsNullOrWhiteSpace(model.ImageURL))
        {
            existing.ImageURL = model.ImageURL;
        }

        await _catalogService.UpdateProductAsync(existing);
        TempData["SuccessMessage"] = $"Folio '{existing.ProductName}' updated successfully!";
        return RedirectToAction(nameof(Products));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        await _catalogService.DeleteProductAsync(id);
        TempData["SuccessMessage"] = "Folio deleted from archive.";
        return RedirectToAction(nameof(Products));
    }

    // ==========================================
    // AISLES / GENRES MANAGEMENT (DATATABLES)
    // ==========================================
    public async Task<IActionResult> Categories()
    {
        var categories = await _catalogService.GetCategoriesAsync();
        return View(categories);
    }

    [HttpGet]
    public IActionResult CreateCategory()
    {
        return View(new CategoryFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var category = new Category
        {
            CategoryName = model.CategoryName.Trim(),
            Slug = string.IsNullOrWhiteSpace(model.Slug) ? model.CategoryName.Trim().ToLower().Replace(" ", "-").Replace("&", "and") : model.Slug.Trim().ToLower(),
            Description = model.Description?.Trim(),
            IconClass = string.IsNullOrWhiteSpace(model.IconClass) ? "bi bi-book" : model.IconClass.Trim()
        };

        await _catalogService.CreateCategoryAsync(category);
        TempData["SuccessMessage"] = $"Aisle '{category.CategoryName}' created successfully!";
        return RedirectToAction(nameof(Categories));
    }

    [HttpGet]
    public async Task<IActionResult> EditCategory(int id)
    {
        var category = await _catalogService.GetCategoryByIdAsync(id);
        if (category == null) return NotFound();

        var viewModel = new CategoryFormViewModel
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            Slug = category.Slug,
            Description = category.Description,
            IconClass = category.IconClass
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCategory(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var existing = await _unitOfWork.Categories.GetByIdAsync(model.CategoryId);
        if (existing == null) return NotFound();

        existing.CategoryName = model.CategoryName.Trim();
        existing.Slug = string.IsNullOrWhiteSpace(model.Slug) ? model.CategoryName.Trim().ToLower().Replace(" ", "-").Replace("&", "and") : model.Slug.Trim().ToLower();
        existing.Description = model.Description?.Trim();
        existing.IconClass = string.IsNullOrWhiteSpace(model.IconClass) ? "bi bi-book" : model.IconClass.Trim();

        await _catalogService.UpdateCategoryAsync(existing);
        TempData["SuccessMessage"] = $"Aisle '{existing.CategoryName}' updated successfully!";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _unitOfWork.Categories.Query()
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.CategoryId == id);

        if (category != null)
        {
            if (category.Products.Any())
            {
                TempData["ErrorMessage"] = "Cannot delete an aisle containing folios. Please reassign or delete folios first.";
                return RedirectToAction(nameof(Categories));
            }

            await _catalogService.DeleteCategoryAsync(id);
            TempData["SuccessMessage"] = "Aisle deleted successfully.";
        }

        return RedirectToAction(nameof(Categories));
    }

    // ==========================================
    // ORDERS MANAGEMENT (DATATABLES)
    // ==========================================
    public async Task<IActionResult> Orders()
    {
        var orders = await _orderService.GetAllOrdersAsync();
        return View(orders);
    }

    [HttpGet]
    public async Task<IActionResult> OrderDetails(int id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);
        if (order == null) return NotFound();
        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateOrderStatus(int orderId, string status)
    {
        try
        {
            var success = await _orderService.UpdateOrderStatusAsync(orderId, status);
            if (success)
            {
                TempData["SuccessMessage"] = $"Order #{orderId} status changed to {status}.";
            }
            else
            {
                TempData["ErrorMessage"] = $"Failed to update Order #{orderId}.";
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(OrderDetails), new { id = orderId });
    }

    private async Task<string> SaveImageFileAsync(IFormFile imageFile)
    {
        var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "books");
        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        var uniqueFileName = $"{Guid.NewGuid():N}_{Path.GetFileName(imageFile.FileName)}";
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await imageFile.CopyToAsync(stream);
        }

        return $"/images/books/{uniqueFileName}";
    }
}
