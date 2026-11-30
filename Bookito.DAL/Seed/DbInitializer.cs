using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Bookito.DAL.Data;
using Bookito.Domain.Entities;
using Bookito.Domain.Enums;

namespace Bookito.DAL.Seed;

public static class DbInitializer
{
    public static async Task SeedAsync(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        // 1. Ensure database is created / migrated
        await context.Database.MigrateAsync();

        // 2. Seed Roles
        string[] roles = [AppRoles.Admin, AppRoles.Customer, AppRoles.Delivery];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // 3. Seed Default Users
        // Admin - Chief Archivist
        var adminEmail = "admin@bookito.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FName = "Chief",
                LName = "Archivist",
                Role = AppRoles.Admin,
                PhoneNumber = "+44 131 496 0800",
                Address = "The Antiquarian Quarters, 12 George Square, Edinburgh EH8 9LJ, UK"
            };
            var result = await userManager.CreateAsync(adminUser, "Admin@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, AppRoles.Admin);
            }
        }

        // Customer - Eleanor Vance
        var customerEmail = "customer@bookito.com";
        var customerUser = await userManager.FindByEmailAsync(customerEmail);
        if (customerUser == null)
        {
            customerUser = new ApplicationUser
            {
                UserName = customerEmail,
                Email = customerEmail,
                EmailConfirmed = true,
                FName = "Eleanor",
                LName = "Vance",
                Role = AppRoles.Customer,
                PhoneNumber = "+44 7700 900142",
                Address = "42 Canongate, Old Town, Edinburgh EH8 8BN, UK"
            };
            var result = await userManager.CreateAsync(customerUser, "Customer@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(customerUser, AppRoles.Customer);
            }
        }

        // Delivery - Archival Courier
        var deliveryEmail = "delivery@bookito.com";
        var deliveryUser = await userManager.FindByEmailAsync(deliveryEmail);
        if (deliveryUser == null)
        {
            deliveryUser = new ApplicationUser
            {
                UserName = deliveryEmail,
                Email = deliveryEmail,
                EmailConfirmed = true,
                FName = "Archival",
                LName = "Courier",
                Role = AppRoles.Delivery,
                PhoneNumber = "+44 131 829 4400",
                Address = "Dispatch Hub #4, Leith Docks, Edinburgh EH6 6QQ, UK"
            };
            var result = await userManager.CreateAsync(deliveryUser, "Delivery@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(deliveryUser, AppRoles.Delivery);
            }
        }

        // 4. Seed Standardized English Aisles / Categories (8 Categories)
        var targetCategories = BookCatalogSeedData.GetCategories();
        var existingCategories = await context.Categories.ToListAsync();

        if (existingCategories.Count == 0 || existingCategories.Any(c => string.IsNullOrEmpty(c.Slug)))
        {
            var hasProductReferences = await context.Products.AnyAsync();
            if (!hasProductReferences && existingCategories.Count > 0)
            {
                context.Categories.RemoveRange(existingCategories);
                await context.SaveChangesAsync();
                existingCategories.Clear();
            }

            if (existingCategories.Count == 0)
            {
                await context.Categories.AddRangeAsync(targetCategories);
                await context.SaveChangesAsync();
                existingCategories = await context.Categories.ToListAsync();
            }
            else
            {
                foreach (var target in targetCategories)
                {
                    var matched = existingCategories.FirstOrDefault(c => 
                        c.Slug == target.Slug || 
                        string.Equals(c.CategoryName, target.CategoryName, StringComparison.OrdinalIgnoreCase));
                    if (matched != null)
                    {
                        matched.CategoryName = target.CategoryName;
                        matched.Slug = target.Slug;
                        matched.Description = target.Description;
                        matched.IconClass = target.IconClass;
                    }
                    else
                    {
                        await context.Categories.AddAsync(target);
                    }
                }
                await context.SaveChangesAsync();
                existingCategories = await context.Categories.ToListAsync();
            }
        }

        var catMap = existingCategories
            .Where(c => !string.IsNullOrEmpty(c.Slug))
            .ToDictionary(c => c.Slug!, c => c.CategoryId);

        // 5. Seed Bookstore Catalog (112 Books across 8 Categories)
        var productCount = await context.Products.CountAsync();
        if (productCount < 100)
        {
            if (productCount > 0)
            {
                var hasOrderDetails = await context.OrderDetails.AnyAsync();
                var hasWishlistItems = await context.WishlistItems.AnyAsync();
                var hasCartDetails = await context.CartDetails.AnyAsync();
                if (!hasOrderDetails && !hasWishlistItems && !hasCartDetails)
                {
                    context.Products.RemoveRange(await context.Products.ToListAsync());
                    await context.SaveChangesAsync();
                    productCount = 0;
                }
            }

            if (productCount == 0)
            {
                var books = BookCatalogSeedData.GetAllBooks(catMap);
                await context.Products.AddRangeAsync(books);
                await context.SaveChangesAsync();
            }
        }

        // Ensure every product has a valid non-empty local ImageURL
        var allProducts = await context.Products.ToListAsync();
        bool needsImgUpdate = false;
        var seedBooks = BookCatalogSeedData.GetAllBooks(catMap);
        var seedImageMap = seedBooks.ToDictionary(b => b.ProductName.Trim(), b => b.ImageURL, StringComparer.OrdinalIgnoreCase);

        foreach (var p in allProducts)
        {
            if (string.IsNullOrWhiteSpace(p.ImageURL) || p.ImageURL.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                if (seedImageMap.TryGetValue(p.ProductName.Trim(), out var mappedUrl))
                {
                    p.ImageURL = mappedUrl;
                }
                else
                {
                    p.ImageURL = "/images/books/default-book-cover.svg";
                }
                needsImgUpdate = true;
            }
        }
        if (needsImgUpdate)
        {
            await context.SaveChangesAsync();
        }

        // 6. Seed Eleanor Vance's Saved Books / Wishlist
        if (customerUser != null)
        {
            var wishlist = await context.Wishlists.Include(w => w.WishlistItems)
                                                 .FirstOrDefaultAsync(w => w.UserId == customerUser.Id);
            if (wishlist == null)
            {
                wishlist = new Wishlist
                {
                    UserId = customerUser.Id,
                    Title = "Eleanor's Reading Sanctum",
                    CreatedAt = DateTime.UtcNow.AddMonths(-6),
                    UpdatedAt = DateTime.UtcNow
                };
                await context.Wishlists.AddAsync(wishlist);
                await context.SaveChangesAsync();

                var targetBooks = await context.Products
                    .Where(p => p.ProductName == "The Secret History" ||
                                p.ProductName == "Atomic Habits" ||
                                p.ProductName == "أرض زيكولا" ||
                                p.ProductName == "The Alchemist" ||
                                p.ProductName == "Dune")
                    .Take(5)
                    .ToListAsync();

                foreach (var book in targetBooks)
                {
                    wishlist.WishlistItems.Add(new WishlistItem
                    {
                        WishlistId = wishlist.WishlistId,
                        ProductId = book.ProductId,
                        AddedDate = DateTime.UtcNow.AddDays(-Random.Shared.Next(1, 45)),
                        Notes = "Must acquire for winter reading session."
                    });
                }
                await context.SaveChangesAsync();
            }

            // 7. Seed an Active Order & Tracking for Eleanor Vance (#BK-89421)
            var existingOrder = await context.Orders.FirstOrDefaultAsync(o => o.UserId == customerUser.Id);
            if (existingOrder == null)
            {
                var bookSecret = await context.Products.FirstOrDefaultAsync(p => p.ProductName == "The Secret History" || p.ProductName == "The Alchemist");
                var bookBabel = await context.Products.FirstOrDefaultAsync(p => p.ProductName == "Atomic Habits" || p.ProductName == "أرض زيكولا");

                if (bookSecret != null && bookBabel != null)
                {
                    var order = new Order
                    {
                        UserId = customerUser.Id,
                        OrderDate = DateTime.UtcNow.AddDays(-2),
                        OrderStatus = OrderStatus.Shipped.ToString(),
                        ComplimentaryBookmark = true,
                        ShippingMethod = "Archival Courier Express (Tracked)",
                        TotalPrice = bookSecret.Price + bookBabel.Price + 4.50m, // plus courier fee
                        StripeSessionId = "cs_live_bookito_archival_89421",
                        StripePaymentIntentId = "pi_bookito_89421_complete",
                        OrderDetails = new List<OrderDetail>
                        {
                            new()
                            {
                                ProductId = bookSecret.ProductId,
                                Quantity = 1,
                                UnitPrice = bookSecret.Price,
                                Status = OrderStatus.Shipped.ToString()
                            },
                            new()
                            {
                                ProductId = bookBabel.ProductId,
                                Quantity = 1,
                                UnitPrice = bookBabel.Price,
                                Status = OrderStatus.Shipped.ToString()
                            }
                        },
                        Payments = new List<Payment>
                        {
                            new()
                            {
                                Amount = bookSecret.Price + bookBabel.Price + 4.50m,
                                PaymentDate = DateTime.UtcNow.AddDays(-2),
                                Method = "Stripe Credit Card (•••• 4242)",
                                Status = "Paid"
                            }
                        },
                        Delivery = new Delivery
                        {
                            DeliveryAddress = customerUser.Address ?? "42 Canongate, Old Town, Edinburgh EH8 8BN, UK",
                            DeliveryDate = DateTime.UtcNow.AddDays(1),
                            DeliveryStatus = OrderStatus.Shipped.ToString()
                        }
                    };

                    await context.Orders.AddAsync(order);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
