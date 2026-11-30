using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Bookito.BLL.DTOs;
using Bookito.BLL.Services.Interfaces;
using Bookito.DAL.Repositories;
using Bookito.Domain.Entities;

namespace Bookito.BLL.Services.Implementations;

public class CartService : ICartService
{
    private readonly IUnitOfWork _unitOfWork;
    private const string SessionCartKey = "Bookito_Cart_Items";
    private const string SessionBookmarkKey = "Bookito_Cart_Bookmark";
    private const string SessionVoucherKey = "Bookito_Cart_Voucher";

    public CartService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CartSummaryDto> GetCartAsync(string? userId, ISession? session)
    {
        CartSummaryDto summary;
        if (!string.IsNullOrEmpty(userId))
        {
            summary = await GetDbCartSummaryAsync(userId);
        }
        else
        {
            summary = await GetSessionCartSummaryAsync(session);
        }

        // Apply bookmark & voucher settings from session
        if (session != null)
        {
            if (session.TryGetValue(SessionBookmarkKey, out var bookmarkBytes) && bookmarkBytes != null)
            {
                summary.ComplimentaryBookmark = BitConverter.ToBoolean(bookmarkBytes, 0);
            }

            if (session.TryGetValue(SessionVoucherKey, out var voucherBytes) && voucherBytes != null)
            {
                var voucher = System.Text.Encoding.UTF8.GetString(voucherBytes);
                summary.VoucherCode = voucher;
                ApplyDiscount(summary, voucher);
            }
        }

        return summary;
    }

    public async Task<CartSummaryDto> AddItemAsync(string? userId, ISession? session, int productId, int quantity)
    {
        if (quantity <= 0) quantity = 1;

        var product = await _unitOfWork.Products.GetByIdAsync(productId);
        if (product == null)
        {
            throw new InvalidOperationException($"Folio with ID {productId} does not exist in the archive.");
        }

        if (product.Quantity <= 0)
        {
            throw new InvalidOperationException("This folio is currently out of stock.");
        }

        if (!string.IsNullOrEmpty(userId))
        {
            var cart = await GetOrCreateDbCartAsync(userId);
            var detail = cart.CartDetails.FirstOrDefault(cd => cd.ProductId == productId);
            if (detail == null)
            {
                if (quantity > product.Quantity)
                {
                    throw new InvalidOperationException($"Maximum available stock reached ({product.Quantity} units available). No more units of this quantity are available.");
                }

                cart.CartDetails.Add(new CartDetail
                {
                    CartId = cart.CartId,
                    ProductId = productId,
                    Quantity = quantity
                });
            }
            else
            {
                var newQty = detail.Quantity + quantity;
                if (newQty > product.Quantity)
                {
                    throw new InvalidOperationException($"Maximum available stock reached ({product.Quantity} units available). No more units of this quantity are available.");
                }
                detail.Quantity = newQty;
            }

            cart.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync();
            return await GetCartAsync(userId, session);
        }
        else
        {
            var sessionCart = GetSessionItems(session);
            if (sessionCart.TryGetValue(productId, out int currentQty))
            {
                var newQty = currentQty + quantity;
                if (newQty > product.Quantity)
                {
                    throw new InvalidOperationException($"Maximum available stock reached ({product.Quantity} units available). No more units of this quantity are available.");
                }
                sessionCart[productId] = newQty;
            }
            else
            {
                if (quantity > product.Quantity)
                {
                    throw new InvalidOperationException($"Maximum available stock reached ({product.Quantity} units available). No more units of this quantity are available.");
                }
                sessionCart[productId] = quantity;
            }

            SaveSessionItems(session, sessionCart);
            return await GetCartAsync(null, session);
        }
    }

    public async Task<CartSummaryDto> UpdateQuantityAsync(string? userId, ISession? session, int productId, int quantity)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(productId);
        if (product == null)
        {
            throw new InvalidOperationException($"Folio with ID {productId} does not exist in the archive.");
        }

        if (quantity <= 0)
        {
            return await RemoveItemAsync(userId, session, productId);
        }

        if (quantity > product.Quantity)
        {
            throw new InvalidOperationException($"Maximum available stock reached ({product.Quantity} units available). No more units of this quantity are available.");
        }

        if (!string.IsNullOrEmpty(userId))
        {
            var cart = await GetOrCreateDbCartAsync(userId);
            var detail = cart.CartDetails.FirstOrDefault(cd => cd.ProductId == productId);
            if (detail != null)
            {
                detail.Quantity = quantity;
                cart.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.SaveChangesAsync();
            }
            return await GetCartAsync(userId, session);
        }
        else
        {
            var sessionCart = GetSessionItems(session);
            sessionCart[productId] = quantity;
            SaveSessionItems(session, sessionCart);
            return await GetCartAsync(null, session);
        }
    }

    public async Task<CartSummaryDto> RemoveItemAsync(string? userId, ISession? session, int productId)
    {
        if (!string.IsNullOrEmpty(userId))
        {
            var cart = await GetOrCreateDbCartAsync(userId);
            var detail = cart.CartDetails.FirstOrDefault(cd => cd.ProductId == productId);
            if (detail != null)
            {
                cart.CartDetails.Remove(detail);
                cart.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.SaveChangesAsync();
            }
            return await GetCartAsync(userId, session);
        }
        else
        {
            var sessionCart = GetSessionItems(session);
            if (sessionCart.ContainsKey(productId))
            {
                sessionCart.Remove(productId);
                SaveSessionItems(session, sessionCart);
            }
            return await GetCartAsync(null, session);
        }
    }

    public async Task<CartSummaryDto> ToggleBookmarkAsync(string? userId, ISession? session, bool enabled)
    {
        if (session != null)
        {
            session.Set(SessionBookmarkKey, BitConverter.GetBytes(enabled));
        }
        return await GetCartAsync(userId, session);
    }

    public async Task<CartSummaryDto> ApplyVoucherAsync(string? userId, ISession? session, string voucherCode)
    {
        if (session != null)
        {
            if (string.IsNullOrWhiteSpace(voucherCode))
            {
                session.Remove(SessionVoucherKey);
            }
            else
            {
                session.Set(SessionVoucherKey, System.Text.Encoding.UTF8.GetBytes(voucherCode.Trim().ToUpperInvariant()));
            }
        }
        return await GetCartAsync(userId, session);
    }

    public async Task ClearCartAsync(string? userId, ISession? session)
    {
        if (!string.IsNullOrEmpty(userId))
        {
            var cart = await _unitOfWork.Carts.Query()
                .Include(c => c.CartDetails)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart != null && cart.CartDetails.Any())
            {
                _unitOfWork.CartDetails.RemoveRange(cart.CartDetails);
                cart.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.SaveChangesAsync();
            }
        }

        if (session != null)
        {
            session.Remove(SessionCartKey);
            session.Remove(SessionVoucherKey);
        }
    }

    public async Task MigrateSessionCartToUserAsync(string userId, ISession session)
    {
        if (session == null) return;

        var sessionItems = GetSessionItems(session);
        if (!sessionItems.Any()) return;

        var cart = await GetOrCreateDbCartAsync(userId);

        foreach (var (productId, quantity) in sessionItems)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(productId);
            if (product == null || product.Quantity <= 0) continue;

            var existing = cart.CartDetails.FirstOrDefault(cd => cd.ProductId == productId);
            if (existing != null)
            {
                existing.Quantity = Math.Min(existing.Quantity + quantity, product.Quantity);
            }
            else
            {
                cart.CartDetails.Add(new CartDetail
                {
                    CartId = cart.CartId,
                    ProductId = productId,
                    Quantity = Math.Min(quantity, product.Quantity)
                });
            }
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();

        session.Remove(SessionCartKey);
    }

    private static void ApplyDiscount(CartSummaryDto summary, string voucher)
    {
        if (string.Equals(voucher, "BOOKITO10", StringComparison.OrdinalIgnoreCase))
        {
            summary.DiscountAmount = Math.Round(summary.Subtotal * 0.10m, 2);
        }
        else if (string.Equals(voucher, "PATRON5", StringComparison.OrdinalIgnoreCase))
        {
            summary.DiscountAmount = 5.00m;
        }
    }

    private async Task<Cart> GetOrCreateDbCartAsync(string userId)
    {
        var cart = await _unitOfWork.Carts.Query()
            .Include(c => c.CartDetails)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null)
        {
            cart = new Cart
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Carts.AddAsync(cart);
            await _unitOfWork.SaveChangesAsync();
        }

        return cart;
    }

    private async Task<CartSummaryDto> GetDbCartSummaryAsync(string userId)
    {
        var cart = await _unitOfWork.Carts.Query()
            .AsNoTracking()
            .Include(c => c.CartDetails)
                .ThenInclude(cd => cd.Product)
                    .ThenInclude(p => p.Category)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        var summary = new CartSummaryDto();
        if (cart == null || !cart.CartDetails.Any())
        {
            return summary;
        }

        foreach (var item in cart.CartDetails)
        {
            if (item.Product == null) continue;

            summary.Items.Add(new CartItemDto
            {
                ProductId = item.ProductId,
                ProductName = item.Product.ProductName,
                Author = item.Product.Author,
                BindingFormat = item.Product.BindingFormat,
                ISBN = item.Product.ISBN,
                UnitPrice = item.Product.Price,
                Quantity = item.Quantity,
                ImageURL = item.Product.ImageURL,
                CategoryName = item.Product.Category?.CategoryName ?? string.Empty,
                StockAvailable = item.Product.Quantity
            });
        }

        return summary;
    }

    private async Task<CartSummaryDto> GetSessionCartSummaryAsync(ISession? session)
    {
        var summary = new CartSummaryDto();
        var sessionItems = GetSessionItems(session);
        if (!sessionItems.Any()) return summary;

        var productIds = sessionItems.Keys.ToList();
        var products = await _unitOfWork.Products.Query()
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => productIds.Contains(p.ProductId))
            .ToDictionaryAsync(p => p.ProductId);

        foreach (var (productId, qty) in sessionItems)
        {
            if (products.TryGetValue(productId, out var product))
            {
                summary.Items.Add(new CartItemDto
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Author = product.Author,
                    BindingFormat = product.BindingFormat,
                    ISBN = product.ISBN,
                    UnitPrice = product.Price,
                    Quantity = qty,
                    ImageURL = product.ImageURL,
                    CategoryName = product.Category?.CategoryName ?? string.Empty,
                    StockAvailable = product.Quantity
                });
            }
        }

        return summary;
    }

    private static Dictionary<int, int> GetSessionItems(ISession? session)
    {
        if (session == null) return new Dictionary<int, int>();
        if (!session.TryGetValue(SessionCartKey, out var bytes) || bytes == null || bytes.Length == 0)
        {
            return new Dictionary<int, int>();
        }

        try
        {
            var json = System.Text.Encoding.UTF8.GetString(bytes);
            return JsonSerializer.Deserialize<Dictionary<int, int>>(json) ?? new Dictionary<int, int>();
        }
        catch
        {
            return new Dictionary<int, int>();
        }
    }

    private static void SaveSessionItems(ISession? session, Dictionary<int, int> items)
    {
        if (session == null) return;
        var json = JsonSerializer.Serialize(items);
        var bytes = System.Text.Encoding.UTF8.GetBytes(json);
        session.Set(SessionCartKey, bytes);
    }
}
