using Microsoft.EntityFrameworkCore;
using Bookito.BLL.Services.Implementations;
using Bookito.DAL.Data;
using Bookito.DAL.Repositories;
using Bookito.Domain.Entities;
using Xunit;

namespace Bookito.Tests;

public class WishlistServiceTests
{
    private ApplicationDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new ApplicationDbContext(options);

        var user = new ApplicationUser
        {
            Id = "patron-01",
            UserName = "eleanor@bookito.archive",
            Email = "eleanor@bookito.archive",
            FName = "Eleanor",
            LName = "Vance"
        };
        context.Users.Add(user);

        var cat = new Category { CategoryId = 1, CategoryName = "Dark Academia & Classics" };
        context.Categories.Add(cat);

        var book1 = new Product
        {
            ProductId = 101,
            ProductName = "The Secret History",
            Author = "Donna Tartt",
            Price = 28.00m,
            Quantity = 10,
            CategoryId = 1,
            Category = cat,
            ImageURL = "/images/books/the-secret-history.svg",
            BindingFormat = "Hardcover (Clothbound)"
        };
        var book2 = new Product
        {
            ProductId = 102,
            ProductName = "Babel",
            Author = "R.F. Kuang",
            Price = 30.00m,
            Quantity = 5,
            CategoryId = 1,
            Category = cat,
            ImageURL = "/images/books/babel.svg",
            BindingFormat = "Hardcover (Clothbound)"
        };

        context.Products.AddRange(book1, book2);
        context.SaveChanges();
        return context;
    }

    [Fact]
    public async Task Wishlist_AddItem_ShouldAddToPatronWishlist()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        using var unitOfWork = new UnitOfWork(context);
        var wishlistService = new WishlistService(unitOfWork);

        // Act
        var result = await wishlistService.AddItemAsync("patron-01", null, 101);

        // Assert
        Assert.Single(result.Items);
        Assert.Equal("The Secret History", result.Items[0].ProductName);
        Assert.Equal(28.00m, result.Items[0].Price);
    }

    [Fact]
    public async Task Wishlist_AddDuplicateItem_ShouldNotDuplicateItem()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        using var unitOfWork = new UnitOfWork(context);
        var wishlistService = new WishlistService(unitOfWork);

        // Act
        await wishlistService.AddItemAsync("patron-01", null, 101);
        var secondResult = await wishlistService.AddItemAsync("patron-01", null, 101);

        // Assert
        Assert.Single(secondResult.Items);
    }

    [Fact]
    public async Task Wishlist_RemoveItem_ShouldRemoveFromPatronWishlist()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        using var unitOfWork = new UnitOfWork(context);
        var wishlistService = new WishlistService(unitOfWork);

        await wishlistService.AddItemAsync("patron-01", null, 101);
        await wishlistService.AddItemAsync("patron-01", null, 102);

        // Act
        var afterRemove = await wishlistService.RemoveItemAsync("patron-01", null, 101);

        // Assert
        Assert.Single(afterRemove.Items);
        Assert.Equal(102, afterRemove.Items[0].ProductId);
    }
}
