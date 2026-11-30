using Microsoft.AspNetCore.Http;
using Bookito.BLL.DTOs;

namespace Bookito.BLL.Services.Interfaces;

public interface IWishlistService
{
    Task<WishlistSummaryDto> GetWishlistAsync(string? userId, ISession? session);
    Task<WishlistSummaryDto> AddItemAsync(string? userId, ISession? session, int productId, string? notes = null);
    Task<WishlistSummaryDto> RemoveItemAsync(string? userId, ISession? session, int productId);
    Task<bool> IsItemInWishlistAsync(string? userId, ISession? session, int productId);
    Task<bool> MoveToCartAsync(string? userId, ISession? session, int productId, ICartService cartService);
    Task<bool> MoveAllToCartAsync(string? userId, ISession? session, ICartService cartService);
    Task ClearWishlistAsync(string? userId, ISession? session);
    Task MigrateSessionWishlistToUserAsync(string userId, ISession session);
}
