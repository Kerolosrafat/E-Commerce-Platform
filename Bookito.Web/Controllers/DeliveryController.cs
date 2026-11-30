using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bookito.BLL.DTOs;
using Bookito.BLL.Services.Interfaces;
using Bookito.Domain.Enums;
using Bookito.Web.ViewModels;

namespace Bookito.Web.Controllers;

[Authorize(Roles = $"{AppRoles.Delivery},{AppRoles.Admin}")]
public class DeliveryController : Controller
{
    private readonly IDeliveryService _deliveryService;

    public DeliveryController(IDeliveryService deliveryService)
    {
        _deliveryService = deliveryService;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> Index(string? status = null)
    {
        var deliveries = await _deliveryService.GetAllDeliveriesAsync(status);
        var allDeliveries = await _deliveryService.GetAllDeliveriesAsync();

        var viewModel = new DeliveryPortalViewModel
        {
            Deliveries = deliveries,
            CurrentFilter = status ?? "All",
            PendingCount = allDeliveries.Count(d => d.DeliveryStatus == DeliveryStatus.Pending),
            ShippedCount = allDeliveries.Count(d => d.DeliveryStatus == DeliveryStatus.Shipped),
            DeliveredCount = allDeliveries.Count(d => d.DeliveryStatus == DeliveryStatus.Delivered)
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> UpdateStatus(int id)
    {
        var delivery = await _deliveryService.GetDeliveryByIdAsync(id);
        if (delivery == null) return NotFound();

        var viewModel = new DeliveryStatusEditViewModel
        {
            DeliveryId = delivery.DeliveryId,
            OrderId = delivery.OrderId,
            CustomerName = delivery.CustomerName ?? "Patron",
            CustomerPhone = delivery.CustomerPhone ?? "N/A",
            DeliveryAddress = delivery.DeliveryAddress,
            DeliveryStatus = delivery.DeliveryStatus,
            TrackingNumber = delivery.TrackingNumber,
            DeliveryNotes = delivery.DeliveryNotes,
            DeliveryDate = delivery.DeliveryDate
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(DeliveryStatusEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var request = new UpdateDeliveryRequestDto
        {
            DeliveryId = model.DeliveryId,
            DeliveryStatus = model.DeliveryStatus,
            TrackingNumber = model.TrackingNumber?.Trim(),
            DeliveryNotes = model.DeliveryNotes?.Trim(),
            DeliveryDate = model.DeliveryDate,
            DeliveryAgentId = CurrentUserId
        };

        var success = await _deliveryService.UpdateDeliveryStatusAsync(request);
        if (success)
        {
            TempData["SuccessMessage"] = $"Shipment #{model.DeliveryId} updated to '{model.DeliveryStatus}'.";
            return RedirectToAction(nameof(Index));
        }

        TempData["ErrorMessage"] = "Failed to update shipment status.";
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickDispatch(int deliveryId)
    {
        var request = new UpdateDeliveryRequestDto
        {
            DeliveryId = deliveryId,
            DeliveryStatus = DeliveryStatus.Shipped,
            TrackingNumber = $"BK-TRK-{DateTime.UtcNow:yyMMdd}-{deliveryId}",
            DeliveryNotes = "Dispatched from Bookito Archival Vault.",
            DeliveryAgentId = CurrentUserId
        };

        await _deliveryService.UpdateDeliveryStatusAsync(request);
        TempData["SuccessMessage"] = $"Archival folio shipment #{deliveryId} dispatched.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickDeliver(int deliveryId)
    {
        var request = new UpdateDeliveryRequestDto
        {
            DeliveryId = deliveryId,
            DeliveryStatus = DeliveryStatus.Delivered,
            DeliveryDate = DateTime.UtcNow,
            DeliveryNotes = "Successfully delivered to patron sanctum.",
            DeliveryAgentId = CurrentUserId
        };

        await _deliveryService.UpdateDeliveryStatusAsync(request);
        TempData["SuccessMessage"] = $"Archival folio shipment #{deliveryId} marked as delivered.";
        return RedirectToAction(nameof(Index));
    }
}
