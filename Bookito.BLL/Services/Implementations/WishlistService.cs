using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Bookito.BLL.DTOs;
using Bookito.BLL.Services.Interfaces;
using Bookito.DAL.Repositories;
using Bookito.Domain.Entities;

namespace Bookito.BLL.Services.Implementations;

public class WishlistService : IWishlistService
{
    private readonly IUnitOfWork _unitOfWork;
    private const string SessionWishlistKey = "Bookito_Wishlist_Items";

    public WishlistService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<WishlistSummaryDto> GetWishlistAsync(string? userId, ISession? session)
    {
        if (!string.IsNullOrEmpty(userId))
        {
            return await GetDbWishlistSummaryAsync(userId);
        }

        return await GetSessionWishlistSummaryAsync(session);
    }

    public async Task<WishlistSummaryDto> AddItemAsync(string? userId, ISession? session, int productId, string? notes = null)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(productId);
        if (product == null)
        {
            throw new InvalidOperationException($"Folio #{productId} does not exist in the archive.");
        }

        if (!string.IsNullOrEmpty(userId))
        {
            var wishlist = await GetOrCreateDbWishlistAsync(userId);
            var existing = wishlist.WishlistItems.FirstOrDefault(wi => wi.ProductId == productId);
            if (existing == null)
            {
                wishlist.WishlistItems.Add(new WishlistItem
                {
                    WishlistId = wishlist.WishlistId,
                    ProductId = productId,
                    AddedDate = DateTime.UtcNow,
                    Notes = notes ?? "Added to personal reading horizon."
                });
                wishlist.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.SaveChangesAsync();
            }
            return await GetDbWishlistSummaryAsync(userId);
        }
        else
        {
            var sessionItems = GetSessionItemIds(session);
            if (!sessionItems.Contains(productId))
            {
                sessionItems.Add(productId);
                SaveSessionItemIds(session, sessionItems);
            }
            return await GetSessionWishlistSummaryAsync(session);
        }
    }

    public async Task<WishlistSummaryDto> RemoveItemAsync(string? userId, ISession? session, int productId)
    {
        if (!string.IsNullOrEmpty(userId))
        {
            var wishlist = await GetOrCreateDbWishlistAsync(userId);
            var item = wishlist.WishlistItems.FirstOrDefault(wi => wi.ProductId == productId);
            if (item != null)
            {
                wishlist.WishlistItems.Remove(item);
                wishlist.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.SaveChangesAsync();
            }
            return await GetDbWishlistSummaryAsync(userId);
        }
        else
        {
            var sessionItems = GetSessionItemIds(session);
            if (sessionItems.Remove(productId))
            {
                SaveSessionItemIds(session, sessionItems);
            }
            return await GetSessionWishlistSummaryAsync(session);
        }
    }

    public async Task<bool> IsItemInWishlistAsync(string? userId, ISession? session, int productId)
    {
        if (!string.IsNullOrEmpty(userId))
        {
            return await _unitOfWork.WishlistItems.Query()
                .AnyAsync(wi => wi.Wishlist!.UserId == userId && wi.ProductId == productId);
        }

        var sessionItems = GetSessionItemIds(session);
        return sessionItems.Contains(productId);
    }

    public async Task<bool> MoveToCartAsync(string? userId, ISession? session, int productId, ICartService cartService)
    {
        await cartService.AddItemAsync(userId, session, productId, 1);
        await RemoveItemAsync(userId, session, productId);
        return true;
    }

    public async Task<bool> MoveAllToCartAsync(string? userId, ISession? session, ICartService cartService)
    {
        var summary = await GetWishlistAsync(userId, session);
        foreach (var item in summary.Items.Where(i => i.InStock))
        {
            await cartService.AddItemAsync(userId, session, item.ProductId, 1);
            await RemoveItemAsync(userId, session, item.ProductId);
        }
        return true;
    }

    public async Task ClearWishlistAsync(string? userId, ISession? session)
    {
        if (!string.IsNullOrEmpty(userId))
        {
            var wishlist = await _unitOfWork.Wishlists.Query()
                .Include(w => w.WishlistItems)
                .FirstOrDefaultAsync(w => w.UserId == userId);

            if (wishlist != null && wishlist.WishlistItems.Any())
            {
                _unitOfWork.WishlistItems.RemoveRange(wishlist.WishlistItems);
                wishlist.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.SaveChangesAsync();
            }
        }

        if (session != null)
        {
            session.Remove(SessionWishlistKey);
        }
    }

    public async Task MigrateSessionWishlistToUserAsync(string userId, ISession session)
    {
        if (session == null) return;

        var sessionItems = GetSessionItemIds(session);
        if (!sessionItems.Any()) return;

        var wishlist = await GetOrCreateDbWishlistAsync(userId);

        foreach (var productId in sessionItems)
        {
            if (!wishlist.WishlistItems.Any(wi => wi.ProductId == productId))
            {
                var product = await _unitOfWork.Products.GetByIdAsync(productId);
                if (product != null)
                {
                    wishlist.WishlistItems.Add(new WishlistItem
                    {
                        WishlistId = wishlist.WishlistId,
                        ProductId = productId,
                        AddedDate = DateTime.UtcNow,
                        Notes = "Migrated from session reading list."
                    });
                }
            }
        }

        wishlist.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();

        session.Remove(SessionWishlistKey);
    }

    private async Task<Wishlist> GetOrCreateDbWishlistAsync(string userId)
    {
        var wishlist = await _unitOfWork.Wishlists.Query()
            .Include(w => w.WishlistItems)
            .FirstOrDefaultAsync(w => w.UserId == userId);

        if (wishlist == null)
        {
            wishlist = new Wishlist
            {
                UserId = userId,
                Title = "Saved Folios",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Wishlists.AddAsync(wishlist);
            await _unitOfWork.SaveChangesAsync();
        }

        return wishlist;
    }

    private async Task<WishlistSummaryDto> GetDbWishlistSummaryAsync(string userId)
    {
        var wishlist = await _unitOfWork.Wishlists.Query()
            .AsNoTracking()
            .Include(w => w.WishlistItems)
                .ThenInclude(wi => wi.Product)
                    .ThenInclude(p => p.Category)
            .FirstOrDefaultAsync(w => w.UserId == userId);

        var summary = new WishlistSummaryDto
        {
            WishlistId = wishlist?.WishlistId ?? 0,
            Title = wishlist?.Title ?? "Saved Folios",
            UserId = userId
        };

        if (wishlist == null || !wishlist.WishlistItems.Any())
        {
            summary.ReadingHorizon = ComputeReadingHorizon(summary.Items);
            return summary;
        }

        foreach (var wi in wishlist.WishlistItems.OrderByDescending(i => i.AddedDate))
        {
            if (wi.Product == null) continue;
            summary.Items.Add(new WishlistItemDto
            {
                WishlistItemId = wi.WishlistItemId,
                ProductId = wi.ProductId,
                ProductName = wi.Product.ProductName,
                Author = wi.Product.Author,
                BindingFormat = wi.Product.BindingFormat,
                ISBN = wi.Product.ISBN,
                Price = wi.Product.Price,
                Rating = wi.Product.Rating,
                ReviewCount = wi.Product.ReviewCount,
                Badge = wi.Product.Badge,
                ImageURL = wi.Product.ImageURL,
                CategoryName = wi.Product.Category?.CategoryName ?? "Archival",
                InStock = wi.Product.Quantity > 0,
                AddedDate = wi.AddedDate,
                Notes = wi.Notes
            });
        }

        summary.ReadingHorizon = ComputeReadingHorizon(summary.Items);
        return summary;
    }

    private async Task<WishlistSummaryDto> GetSessionWishlistSummaryAsync(ISession? session)
    {
        var summary = new WishlistSummaryDto
        {
            Title = "Saved Folios (Guest Archive)"
        };

        var sessionIds = GetSessionItemIds(session);
        if (!sessionIds.Any())
        {
            summary.ReadingHorizon = ComputeReadingHorizon(summary.Items);
            return summary;
        }

        var products = await _unitOfWork.Products.Query()
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => sessionIds.Contains(p.ProductId))
            .ToListAsync();

        foreach (var product in products)
        {
            summary.Items.Add(new WishlistItemDto
            {
                WishlistItemId = 0,
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Author = product.Author,
                BindingFormat = product.BindingFormat,
                ISBN = product.ISBN,
                Price = product.Price,
                Rating = product.Rating,
                ReviewCount = product.ReviewCount,
                Badge = product.Badge,
                ImageURL = product.ImageURL,
                CategoryName = product.Category?.CategoryName ?? "Archival",
                InStock = product.Quantity > 0,
                AddedDate = DateTime.UtcNow
            });
        }

        summary.ReadingHorizon = ComputeReadingHorizon(summary.Items);
        return summary;
    }

    private static ReadingHorizonDto ComputeReadingHorizon(List<WishlistItemDto> items)
    {
        var horizon = new ReadingHorizonDto();
        if (!items.Any())
        {
            horizon.PrimaryFocus = "Eclectic Archive";
            horizon.SummaryText = "Add folios to your reading sanctum to see your literary horizon breakdown.";
            return horizon;
        }

        var total = items.Count;
        var groups = items.GroupBy(i => i.CategoryName)
            .Select(g => new GenreShareDto
            {
                GenreName = g.Key,
                Count = g.Count(),
                Percentage = (int)Math.Round((double)g.Count() / total * 100)
            })
            .OrderByDescending(g => g.Percentage)
            .ToList();

        horizon.Genres = groups;
        var topGenre = groups.FirstOrDefault()?.GenreName ?? "Eclectic";
        horizon.PrimaryFocus = topGenre;
        horizon.SummaryText = $"Your reading horizon currently leans {groups.FirstOrDefault()?.Percentage ?? 0}% toward {topGenre}.";

        return horizon;
    }

    private static HashSet<int> GetSessionItemIds(ISession? session)
    {
        if (session == null) return new HashSet<int>();
        if (!session.TryGetValue(SessionWishlistKey, out var bytes) || bytes == null || bytes.Length == 0)
        {
            return new HashSet<int>();
        }

        try
        {
            var json = System.Text.Encoding.UTF8.GetString(bytes);
            return JsonSerializer.Deserialize<HashSet<int>>(json) ?? new HashSet<int>();
        }
        catch
        {
            return new HashSet<int>();
        }
    }

    private static void SaveSessionItemIds(ISession? session, HashSet<int> items)
    {
        if (session == null) return;
        var json = JsonSerializer.Serialize(items);
        var bytes = System.Text.Encoding.UTF8.GetBytes(json);
        session.Set(SessionWishlistKey, bytes);
    }
}
