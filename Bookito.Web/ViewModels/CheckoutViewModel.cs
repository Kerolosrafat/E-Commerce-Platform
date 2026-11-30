using System.ComponentModel.DataAnnotations;
using Bookito.BLL.DTOs;

namespace Bookito.Web.ViewModels;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Full Name is required.")]
    [Display(Name = "Patron Full Name")]
    [MaxLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address format.")]
    [Display(Name = "Archival Contact Email")]
    public string CustomerEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone Number is required.")]
    [Phone(ErrorMessage = "Invalid phone number format.")]
    [Display(Name = "Contact Telephone")]
    public string CustomerPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Delivery Address is required.")]
    [MaxLength(300)]
    [Display(Name = "Archival Delivery Address")]
    public string ShippingAddress { get; set; } = string.Empty;

    [Display(Name = "Dispatch & Packaging Method")]
    public string ShippingMethod { get; set; } = "Archival Courier Express (Tracked)";

    [Display(Name = "Include Bookito Embossed Bookmark (Complimentary)")]
    public bool ComplimentaryBookmark { get; set; } = true;

    [Display(Name = "Special Handling Instructions / Curatorial Notes")]
    [MaxLength(500)]
    public string? OrderNotes { get; set; }

    public CartSummaryDto Cart { get; set; } = new();

    public string StripePublishableKey { get; set; } = string.Empty;
}

public class OrderConfirmationViewModel
{
    public OrderDto Order { get; set; } = new();
    public bool IsNewlyPaid { get; set; }
}
