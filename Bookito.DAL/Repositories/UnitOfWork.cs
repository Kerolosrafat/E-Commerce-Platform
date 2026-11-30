using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore.Storage;
using Bookito.DAL.Data;
using Bookito.Domain.Entities;

namespace Bookito.DAL.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private readonly ConcurrentDictionary<Type, object> _repositories = new();
    private IDbContextTransaction? _transaction;
    private bool _disposed;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Products = new GenericRepository<Product>(_context);
        Categories = new GenericRepository<Category>(_context);
        Carts = new GenericRepository<Cart>(_context);
        CartDetails = new GenericRepository<CartDetail>(_context);
        Wishlists = new GenericRepository<Wishlist>(_context);
        WishlistItems = new GenericRepository<WishlistItem>(_context);
        Orders = new GenericRepository<Order>(_context);
        OrderDetails = new GenericRepository<OrderDetail>(_context);
        Payments = new GenericRepository<Payment>(_context);
        Deliveries = new GenericRepository<Delivery>(_context);
        WebhookEvents = new GenericRepository<WebhookEventRecord>(_context);
    }

    public IGenericRepository<Product> Products { get; }
    public IGenericRepository<Category> Categories { get; }
    public IGenericRepository<Cart> Carts { get; }
    public IGenericRepository<CartDetail> CartDetails { get; }
    public IGenericRepository<Wishlist> Wishlists { get; }
    public IGenericRepository<WishlistItem> WishlistItems { get; }
    public IGenericRepository<Order> Orders { get; }
    public IGenericRepository<OrderDetail> OrderDetails { get; }
    public IGenericRepository<Payment> Payments { get; }
    public IGenericRepository<Delivery> Deliveries { get; }
    public IGenericRepository<WebhookEventRecord> WebhookEvents { get; }

    public ApplicationDbContext Context => _context;

    public IGenericRepository<T> Repository<T>() where T : class
    {
        return (IGenericRepository<T>)_repositories.GetOrAdd(typeof(T), _ => new GenericRepository<T>(_context));
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IDbContextTransaction> BeginTransactionAsync()
    {
        _transaction ??= await _context.Database.BeginTransactionAsync();
        return _transaction;
    }

    public async Task CommitTransactionAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
            }
        }
        catch
        {
            await RollbackTransactionAsync();
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    public async ValueTask DisposeAsync()
    {
        if (_transaction != null)
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
        await _context.DisposeAsync();
        Dispose(false);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _transaction?.Dispose();
                _context.Dispose();
            }
            _disposed = true;
        }
    }
}
