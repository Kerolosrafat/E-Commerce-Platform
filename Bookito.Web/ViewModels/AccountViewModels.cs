using System.ComponentModel.DataAnnotations;
using Bookito.BLL.DTOs;

namespace Bookito.Web.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address format.")]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Remember Me")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "First Name is required.")]
    [Display(Name = "First Name")]
    [MaxLength(50)]
    public string FName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last Name is required.")]
    [Display(Name = "Last Name")]
    [MaxLength(50)]
    public string LName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Invalid phone number.")]
    [Display(Name = "Phone Number")]
    public string? PhoneNumber { get; set; }

    [MaxLength(200)]
    [Display(Name = "Default Delivery Address")]
    public string? Address { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Confirm Password")]
    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}

public class UserProfileViewModel
{
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "First Name is required.")]
    [Display(Name = "First Name")]
    public string FName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last Name is required.")]
    [Display(Name = "Last Name")]
    public string LName { get; set; } = string.Empty;

    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Phone Number")]
    public string? PhoneNumber { get; set; }

    [Display(Name = "Delivery Address")]
    public string? Address { get; set; }

    [Display(Name = "Reading Sanctum Locale")]
    public string? ReadingLocale { get; set; }

    [Display(Name = "Patron Guild Tier")]
    public string? PatronTier { get; set; }

    public decimal CreditBalance { get; set; }
    public int RewardPoints { get; set; }
    public int AnnualReadingGoal { get; set; } = 52;
    public int BooksReadThisYear { get; set; } = 37;
    public int GoalPercentage => (int)Math.Min(100, Math.Round((double)BooksReadThisYear / (AnnualReadingGoal > 0 ? AnnualReadingGoal : 1) * 100));

    public string? Role { get; set; }
    public int SavedBooksCount { get; set; }
    public List<OrderDto> RecentOrders { get; set; } = new();
    public OrderDto? ActiveOrderTracking { get; set; }
}
