using Microsoft.EntityFrameworkCore;
using Bookito.BLL.DTOs;
using Bookito.BLL.Services.Implementations;
using Bookito.DAL.Data;
using Bookito.DAL.Repositories;
using Bookito.Domain.Entities;
using Xunit;

namespace Bookito.Tests;

public class CatalogSearchTests
{
    private ApplicationDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new ApplicationDbContext(options);

        // Seed sample categories & book folios
        var catAcademia = new Category { CategoryId = 1, CategoryName = "Dark Academia & Classics", IconClass = "bi bi-mortarboard" };
        var catMagical = new Category { CategoryId = 2, CategoryName = "Magical Realism & Fables", IconClass = "bi bi-stars" };

        context.Categories.AddRange(catAcademia, catMagical);

        context.Products.AddRange(
            new Product
            {
                ProductId = 1,
                ProductName = "The Secret History",
                Author = "Donna Tartt",
                Description = "A masterclass in psychological suspense set in a Vermont college.",
                Price = 28.00m,
                Quantity = 18,
                CategoryId = 1,
                Category = catAcademia,
                BindingFormat = "Hardcover (Clothbound)",
                ISBN = "978-0-14-016777-1"
            },
            new Product
            {
                ProductId = 2,
                ProductName = "Babel: An Arcane History",
                Author = "R.F. Kuang",
                Description = "A thematic historical fantasy about translation and student rebellion at Oxford.",
                Price = 30.00m,
                Quantity = 14,
                CategoryId = 1,
                Category = catAcademia,
                BindingFormat = "Hardcover (Clothbound)",
                ISBN = "978-0-06-302142-6"
            },
            new Product
            {
                ProductId = 3,
                ProductName = "Piranesi",
                Author = "Susanna Clarke",
                Description = "An endless labyrinth of halls lined with thousands of classical statues.",
                Price = 22.00m,
                Quantity = 22,
                CategoryId = 2,
                Category = catMagical,
                BindingFormat = "Hardcover (Quarter Leather)",
                ISBN = "978-1-63557-563-7"
            },
            new Product
            {
                ProductId = 4,
                ProductName = "The Master and Margarita",
                Author = "Mikhail Bulgakov",
                Description = "The Devil visits Soviet Moscow in an incandescent satirical masterpiece.",
                Price = 26.00m,
                Quantity = 11,
                CategoryId = 2,
                Category = catMagical,
                BindingFormat = "Deckle Edge Edition",
                ISBN = "978-0-14-310827-6"
            }
        );

        context.SaveChanges();
        return context;
    }

    [Fact]
    public async Task Catalog_Search_ByKeyword_ShouldReturnMatchingFolios()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        using var unitOfWork = new UnitOfWork(context);
        var catalogService = new CatalogService(unitOfWork);

        // Act (Search by author or title)
        var result = await catalogService.GetProductsAsync(new CatalogFilterParams
        {
            Search = "Donna Tartt"
        });

        // Assert (Should match The Secret History)
        Assert.Equal(1, result.TotalItems);
        Assert.Contains(result.Items, p => p.ProductName == "The Secret History");
    }

    [Fact]
    public async Task Catalog_Filter_ByCategory_ShouldReturnOnlyFoliosOfThatAisle()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        using var unitOfWork = new UnitOfWork(context);
        var catalogService = new CatalogService(unitOfWork);

        // Act
        var result = await catalogService.GetProductsAsync(new CatalogFilterParams
        {
            CategoryId = 1 // Dark Academia
        });

        // Assert
        Assert.Equal(2, result.TotalItems);
        Assert.All(result.Items, p => Assert.Equal(1, p.CategoryId));
    }

    [Fact]
    public async Task Catalog_Filter_ByPriceRange_ShouldReturnCorrectBounds()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        using var unitOfWork = new UnitOfWork(context);
        var catalogService = new CatalogService(unitOfWork);

        // Act (Filter between £20 and £27)
        var result = await catalogService.GetProductsAsync(new CatalogFilterParams
        {
            MinPrice = 20m,
            MaxPrice = 27m
        });

        // Assert (Should return Piranesi @ £22 and Master & Margarita @ £26)
        Assert.Equal(2, result.TotalItems);
        Assert.All(result.Items, p => Assert.InRange(p.Price, 20m, 27m));
    }

    [Fact]
    public async Task Catalog_Sort_ByPriceAscending_ShouldSortLowestFirst()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        using var unitOfWork = new UnitOfWork(context);
        var catalogService = new CatalogService(unitOfWork);

        // Act
        var result = await catalogService.GetProductsAsync(new CatalogFilterParams
        {
            SortBy = "price_asc"
        });

        // Assert (£22 -> £26 -> £28 -> £30)
        Assert.Equal(4, result.Items.Count);
        Assert.Equal(22.00m, result.Items[0].Price);
        Assert.Equal(30.00m, result.Items[3].Price);
    }
}
