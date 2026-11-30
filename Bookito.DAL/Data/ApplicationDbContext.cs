using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Bookito.Domain.Entities;

namespace Bookito.DAL.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartDetail> CartDetails => Set<CartDetail>();
    public DbSet<Wishlist> Wishlists => Set<Wishlist>();
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Delivery> Deliveries => Set<Delivery>();
    public DbSet<WebhookEventRecord> WebhookEvents => Set<WebhookEventRecord>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Category (Aisles / Genres)
        builder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.CategoryId);
            entity.Property(c => c.CategoryName).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Slug).HasMaxLength(100);
            entity.HasIndex(c => c.CategoryName);
            entity.HasIndex(c => c.Slug);
        });

        // Product (Books / Folios)
        builder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.ProductId);
            entity.Property(p => p.ProductName).IsRequired().HasMaxLength(250);
            entity.Property(p => p.Author).HasMaxLength(200);
            entity.Property(p => p.Publisher).HasMaxLength(200);
            entity.Property(p => p.BindingFormat).HasMaxLength(100);
            entity.Property(p => p.ISBN).HasMaxLength(50);
            entity.Property(p => p.Language).HasMaxLength(50).HasDefaultValue("English");
            entity.Property(p => p.Badge).HasMaxLength(100);
            entity.Property(p => p.Price).HasPrecision(18, 2);
            entity.HasIndex(p => p.ProductName);
            entity.HasIndex(p => p.Author);
            entity.HasIndex(p => p.CategoryId);
            entity.HasIndex(p => p.Price);
            entity.HasIndex(p => p.IsFeatured);
            entity.HasIndex(p => p.Language);

            // M:1 Product -> Category
            entity.HasOne(p => p.Category)
                  .WithMany(c => c.Products)
                  .HasForeignKey(p => p.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Cart
        builder.Entity<Cart>(entity =>
        {
            entity.HasKey(c => c.CartId);
            entity.HasIndex(c => c.UserId);

            // M:1 Cart -> User
            entity.HasOne(c => c.User)
                  .WithMany(u => u.Carts)
                  .HasForeignKey(c => c.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // CartDetail
        builder.Entity<CartDetail>(entity =>
        {
            entity.HasKey(cd => cd.CartDetailId);
            entity.HasIndex(cd => new { cd.CartId, cd.ProductId });

            // M:1 CartDetail -> Cart
            entity.HasOne(cd => cd.Cart)
                  .WithMany(c => c.CartDetails)
                  .HasForeignKey(cd => cd.CartId)
                  .OnDelete(DeleteBehavior.Cascade);

            // M:1 CartDetail -> Product
            entity.HasOne(cd => cd.Product)
                  .WithMany(p => p.CartDetails)
                  .HasForeignKey(cd => cd.ProductId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Wishlist
        builder.Entity<Wishlist>(entity =>
        {
            entity.HasKey(w => w.WishlistId);
            entity.HasIndex(w => w.UserId);

            // M:1 Wishlist -> User
            entity.HasOne(w => w.User)
                  .WithMany(u => u.Wishlists)
                  .HasForeignKey(w => w.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // WishlistItem
        builder.Entity<WishlistItem>(entity =>
        {
            entity.HasKey(wi => wi.WishlistItemId);
            entity.HasIndex(wi => new { wi.WishlistId, wi.ProductId });

            // M:1 WishlistItem -> Wishlist
            entity.HasOne(wi => wi.Wishlist)
                  .WithMany(w => w.WishlistItems)
                  .HasForeignKey(wi => wi.WishlistId)
                  .OnDelete(DeleteBehavior.Cascade);

            // M:1 WishlistItem -> Product
            entity.HasOne(wi => wi.Product)
                  .WithMany(p => p.WishlistItems)
                  .HasForeignKey(wi => wi.ProductId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Order
        builder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.OrderId);
            entity.Property(o => o.TotalPrice).HasPrecision(18, 2);
            entity.Property(o => o.OrderStatus).IsRequired().HasMaxLength(50);
            entity.Property(o => o.ShippingMethod).HasMaxLength(100);
            entity.HasIndex(o => o.UserId);
            entity.HasIndex(o => o.OrderStatus);
            entity.HasIndex(o => o.OrderDate);
            entity.HasIndex(o => o.StripeSessionId);

            // M:1 Order -> User
            entity.HasOne(o => o.User)
                  .WithMany(u => u.Orders)
                  .HasForeignKey(o => o.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // OrderDetail
        builder.Entity<OrderDetail>(entity =>
        {
            entity.HasKey(od => od.OrderDetailId);
            entity.Property(od => od.UnitPrice).HasPrecision(18, 2);
            entity.Property(od => od.Status).IsRequired().HasMaxLength(50);
            entity.HasIndex(od => od.OrderId);
            entity.HasIndex(od => od.ProductId);

            // M:1 OrderDetail -> Order
            entity.HasOne(od => od.Order)
                  .WithMany(o => o.OrderDetails)
                  .HasForeignKey(od => od.OrderId)
                  .OnDelete(DeleteBehavior.Cascade);

            // M:1 OrderDetail -> Product
            entity.HasOne(od => od.Product)
                  .WithMany(p => p.OrderDetails)
                  .HasForeignKey(od => od.ProductId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Payment
        builder.Entity<Payment>(entity =>
        {
            entity.HasKey(p => p.PaymentId);
            entity.Property(p => p.Amount).HasPrecision(18, 2);
            entity.Property(p => p.Method).IsRequired().HasMaxLength(50);
            entity.HasIndex(p => p.OrderId);

            // M:1 Payment -> Order
            entity.HasOne(p => p.Order)
                  .WithMany(o => o.Payments)
                  .HasForeignKey(p => p.OrderId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Delivery (1:1 with Order)
        builder.Entity<Delivery>(entity =>
        {
            entity.HasKey(d => d.DeliveryId);
            entity.Property(d => d.DeliveryAddress).IsRequired().HasMaxLength(500);
            entity.Property(d => d.DeliveryStatus).IsRequired().HasMaxLength(50);
            entity.HasIndex(d => d.OrderId).IsUnique();
            entity.HasIndex(d => d.DeliveryStatus);

            // 1:1 Delivery <-> Order
            entity.HasOne(d => d.Order)
                  .WithOne(o => o.Delivery)
                  .HasForeignKey<Delivery>(d => d.OrderId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // WebhookEvents Idempotency
        builder.Entity<WebhookEventRecord>(entity =>
        {
            entity.HasKey(w => w.Id);
            entity.HasIndex(w => w.EventId).IsUnique();
        });
    }
}
