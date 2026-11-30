using Microsoft.AspNetCore.Http;
using Bookito.BLL.DTOs;

namespace Bookito.BLL.Services.Interfaces;

public interface ICartService
{
    Task<CartSummaryDto> GetCartAsync(string? userId, ISession? session);
    Task<CartSummaryDto> AddItemAsync(string? userId, ISession? session, int productId, int quantity);
    Task<CartSummaryDto> UpdateQuantityAsync(string? userId, ISession? session, int productId, int quantity);
    Task<CartSummaryDto> RemoveItemAsync(string? userId, ISession? session, int productId);
    Task<CartSummaryDto> ToggleBookmarkAsync(string? userId, ISession? session, bool enabled);
    Task<CartSummaryDto> ApplyVoucherAsync(string? userId, ISession? session, string voucherCode);
    Task ClearCartAsync(string? userId, ISession? session);
    Task MigrateSessionCartToUserAsync(string userId, ISession session);
}
