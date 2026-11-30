using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Bookito.BLL.Services.Interfaces;
using Bookito.Domain.Entities;
using Bookito.Domain.Enums;
using Bookito.Web.ViewModels;

namespace Bookito.Web.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ICartService _cartService;
    private readonly IWishlistService _wishlistService;
    private readonly IOrderService _orderService;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ICartService cartService,
        IWishlistService wishlistService,
        IOrderService orderService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _cartService = cartService;
        _wishlistService = wishlistService;
        _orderService = orderService;
    }

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    [HttpGet]
    public IActionResult Register(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View(new RegisterViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FName = model.FName.Trim(),
            LName = model.LName.Trim(),
            PhoneNumber = model.PhoneNumber?.Trim(),
            Address = model.Address?.Trim(),
            ReadingLocale = "Edinburgh, Scotland (GMT+1)",
            PatronTier = "New Patron",
            CreditBalance = 10.00m,
            RewardPoints = 50,
            AnnualReadingGoal = 50,
            BooksReadThisYear = 0,
            Role = AppRoles.Customer
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, AppRoles.Customer);
            await _signInManager.SignInAsync(user, isPersistent: false);

            // Migrate anonymous session cart and wishlist
            await _cartService.MigrateSessionCartToUserAsync(user.Id, HttpContext.Session);
            await _wishlistService.MigrateSessionWishlistToUserAsync(user.Id, HttpContext.Session);

            TempData["SuccessMessage"] = $"Welcome to Bookito, {user.FName}!";

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Invalid archival credentials.");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            // Migrate session data
            await _cartService.MigrateSessionCartToUserAsync(user.Id, HttpContext.Session);
            await _wishlistService.MigrateSessionWishlistToUserAsync(user.Id, HttpContext.Session);

            TempData["SuccessMessage"] = $"Welcome back to Bookito, {user.FName}!";

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            if (await _userManager.IsInRoleAsync(user, AppRoles.Admin))
            {
                return RedirectToAction("Index", "Admin");
            }
            if (await _userManager.IsInRoleAsync(user, AppRoles.Delivery))
            {
                return RedirectToAction("Index", "Delivery");
            }

            return RedirectToAction("Index", "Home");
        }

        if (result.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Account locked out due to multiple failed access attempts. Please try again shortly.");
            return View(model);
        }

        ModelState.AddModelError(string.Empty, "Invalid email or password.");
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        TempData["SuccessMessage"] = "You have departed the archive safely.";
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var user = await _userManager.FindByIdAsync(CurrentUserId!);
        if (user == null) return NotFound();

        var orders = await _orderService.GetUserOrdersAsync(user.Id);
        var wishlist = await _wishlistService.GetWishlistAsync(user.Id, null);
        var activeOrder = orders.FirstOrDefault(o => o.OrderStatus == OrderStatus.Shipped || o.OrderStatus == OrderStatus.PaidProcessing);

        var viewModel = new UserProfileViewModel
        {
            UserId = user.Id,
            FName = user.FName,
            LName = user.LName,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            Address = user.Address,
            ReadingLocale = user.ReadingLocale ?? "Edinburgh, Scotland (GMT+1)",
            PatronTier = user.PatronTier ?? "Member since Nov 2021",
            CreditBalance = user.CreditBalance > 0 ? user.CreditBalance : 42.50m,
            RewardPoints = user.RewardPoints > 0 ? user.RewardPoints : 380,
            AnnualReadingGoal = user.AnnualReadingGoal > 0 ? user.AnnualReadingGoal : 52,
            BooksReadThisYear = user.BooksReadThisYear > 0 ? user.BooksReadThisYear : 37,
            Role = user.Role,
            SavedBooksCount = wishlist.TotalItems,
            RecentOrders = orders.Take(5).ToList(),
            ActiveOrderTracking = activeOrder
        };

        return View(viewModel);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(UserProfileViewModel model)
    {
        var user = await _userManager.FindByIdAsync(CurrentUserId!);
        if (user == null) return NotFound();

        if (!ModelState.IsValid)
        {
            model.RecentOrders = (await _orderService.GetUserOrdersAsync(user.Id)).Take(5).ToList();
            return View(model);
        }

        user.FName = model.FName.Trim();
        user.LName = model.LName.Trim();
        user.PhoneNumber = model.PhoneNumber?.Trim();
        user.Address = model.Address?.Trim();
        user.ReadingLocale = model.ReadingLocale?.Trim();
        user.AnnualReadingGoal = model.AnnualReadingGoal;

        var result = await _userManager.UpdateAsync(user);
        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = "Your patron dossier has been updated.";
            return RedirectToAction(nameof(Profile));
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        model.RecentOrders = (await _orderService.GetUserOrdersAsync(user.Id)).Take(5).ToList();
        return View(model);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> MyOrders()
    {
        var orders = await _orderService.GetUserOrdersAsync(CurrentUserId!);
        return View(orders);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> OrderDetails(int id)
    {
        var userId = User.IsInRole(AppRoles.Admin) || User.IsInRole(AppRoles.Delivery) ? null : CurrentUserId;
        var order = await _orderService.GetOrderByIdAsync(id, userId);

        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }
}
