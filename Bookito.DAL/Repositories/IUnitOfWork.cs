using Microsoft.EntityFrameworkCore.Storage;
using Bookito.DAL.Data;
using Bookito.Domain.Entities;

namespace Bookito.DAL.Repositories;

public interface IUnitOfWork : IDisposable, IAsyncDisposable
{
    IGenericRepository<Product> Products { get; }
    IGenericRepository<Category> Categories { get; }
    IGenericRepository<Cart> Carts { get; }
    IGenericRepository<CartDetail> CartDetails { get; }
    IGenericRepository<Wishlist> Wishlists { get; }
    IGenericRepository<WishlistItem> WishlistItems { get; }
    IGenericRepository<Order> Orders { get; }
    IGenericRepository<OrderDetail> OrderDetails { get; }
    IGenericRepository<Payment> Payments { get; }
    IGenericRepository<Delivery> Deliveries { get; }
    IGenericRepository<WebhookEventRecord> WebhookEvents { get; }

    IGenericRepository<T> Repository<T>() where T : class;

    ApplicationDbContext Context { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<IDbContextTransaction> BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
