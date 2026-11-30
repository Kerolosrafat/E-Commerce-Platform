using Microsoft.EntityFrameworkCore;
using Bookito.BLL.DTOs;
using Bookito.BLL.Services.Interfaces;
using Bookito.DAL.Repositories;
using Bookito.Domain.Entities;

namespace Bookito.BLL.Services.Implementations;

public class CatalogService : ICatalogService
{
    private readonly IUnitOfWork _unitOfWork;

    public CatalogService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<ProductDto>> GetProductsAsync(CatalogFilterParams filterParams)
    {
        var query = _unitOfWork.Products.Query()
            .AsNoTracking()
            .Include(p => p.Category)
            .AsQueryable();

        // 1. Keyword search (title, author, description, isbn)
        if (!string.IsNullOrWhiteSpace(filterParams.Search))
        {
            var search = filterParams.Search.Trim().ToLower();
            query = query.Where(p => p.ProductName.ToLower().Contains(search) ||
                                     p.Author.ToLower().Contains(search) ||
                                     p.ISBN.ToLower().Contains(search) ||
                                     p.Description.ToLower().Contains(search));
        }

        // 2. Category / Aisle filter
        if (filterParams.CategoryId.HasValue && filterParams.CategoryId.Value > 0)
        {
            query = query.Where(p => p.CategoryId == filterParams.CategoryId.Value);
        }
        else if (!string.IsNullOrWhiteSpace(filterParams.CategorySlug))
        {
            var slug = filterParams.CategorySlug.Trim().ToLower();
            query = query.Where(p => p.Category != null && p.Category.Slug != null && p.Category.Slug.ToLower() == slug);
        }

        // 2b. Language filter
        if (!string.IsNullOrWhiteSpace(filterParams.Language))
        {
            var lang = filterParams.Language.Trim().ToLower();
            query = query.Where(p => p.Language.ToLower() == lang);
        }

        // 3. Binding Format filter
        if (!string.IsNullOrWhiteSpace(filterParams.BindingFormat))
        {
            var format = filterParams.BindingFormat.Trim().ToLower();
            query = query.Where(p => p.BindingFormat.ToLower().Contains(format));
        }

        // 4. Special flags
        if (filterParams.IsFeatured.HasValue && filterParams.IsFeatured.Value)
        {
            query = query.Where(p => p.IsFeatured);
        }
        if (filterParams.IsSignedCopy.HasValue && filterParams.IsSignedCopy.Value)
        {
            query = query.Where(p => p.IsSignedCopy);
        }

        // 5. Price range filter
        if (filterParams.MinPrice.HasValue)
        {
            query = query.Where(p => p.Price >= filterParams.MinPrice.Value);
        }
        if (filterParams.MaxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= filterParams.MaxPrice.Value);
        }

        // 6. Sorting
        query = filterParams.SortBy switch
        {
            "price_asc" => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            "rating" => query.OrderByDescending(p => p.Rating).ThenByDescending(p => p.ReviewCount),
            "title_asc" => query.OrderBy(p => p.ProductName),
            "title_desc" => query.OrderByDescending(p => p.ProductName),
            "newest" => query.OrderByDescending(p => p.ProductId),
            _ => query.OrderByDescending(p => p.IsFeatured).ThenBy(p => p.ProductName)
        };

        // Total count before pagination
        var totalItems = await query.CountAsync();

        var page = filterParams.Page > 0 ? filterParams.Page : 1;
        var pageSize = filterParams.PageSize > 0 ? filterParams.PageSize : 9;

        // Paginated query
        var products = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductDto
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                Author = p.Author,
                Translator = p.Translator,
                Publisher = p.Publisher,
                BindingFormat = p.BindingFormat,
                ISBN = p.ISBN,
                Pages = p.Pages,
                Rating = p.Rating,
                ReviewCount = p.ReviewCount,
                Badge = p.Badge,
                Description = p.Description,
                EditorialQuote = p.EditorialQuote,
                ReaderReviewQuote = p.ReaderReviewQuote,
                IsSignedCopy = p.IsSignedCopy,
                IsFeatured = p.IsFeatured,
                Price = p.Price,
                Quantity = p.Quantity,
                ImageURL = p.ImageURL,
                CategoryId = p.CategoryId,
                CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty,
                CategorySlug = p.Category != null ? p.Category.Slug : null,
                Language = p.Language,
                PublicationYear = p.PublicationYear
            })
            .ToListAsync();

        return new PagedResult<ProductDto>
        {
            Items = products,
            TotalItems = totalItems,
            PageNumber = page,
            PageSize = pageSize
        };
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        var product = await _unitOfWork.Products.Query()
            .AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductId == id);

        if (product == null) return null;

        return new ProductDto
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Author = product.Author,
            Translator = product.Translator,
            Publisher = product.Publisher,
            BindingFormat = product.BindingFormat,
            ISBN = product.ISBN,
            Pages = product.Pages,
            Rating = product.Rating,
            ReviewCount = product.ReviewCount,
            Badge = product.Badge,
            Description = product.Description,
            EditorialQuote = product.EditorialQuote,
            ReaderReviewQuote = product.ReaderReviewQuote,
            IsSignedCopy = product.IsSignedCopy,
            IsFeatured = product.IsFeatured,
            Price = product.Price,
            Quantity = product.Quantity,
            ImageURL = product.ImageURL,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.CategoryName ?? string.Empty,
            CategorySlug = product.Category?.Slug,
            Language = product.Language,
            PublicationYear = product.PublicationYear
        };
    }

    public async Task<List<ProductDto>> GetFeaturedProductsAsync(int count = 8)
    {
        return await _unitOfWork.Products.Query()
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsFeatured)
            .OrderByDescending(p => p.Rating)
            .Take(count)
            .Select(p => new ProductDto
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                Author = p.Author,
                Translator = p.Translator,
                Publisher = p.Publisher,
                BindingFormat = p.BindingFormat,
                ISBN = p.ISBN,
                Pages = p.Pages,
                Rating = p.Rating,
                ReviewCount = p.ReviewCount,
                Badge = p.Badge,
                Description = p.Description,
                EditorialQuote = p.EditorialQuote,
                ReaderReviewQuote = p.ReaderReviewQuote,
                IsSignedCopy = p.IsSignedCopy,
                IsFeatured = p.IsFeatured,
                Price = p.Price,
                Quantity = p.Quantity,
                ImageURL = p.ImageURL,
                CategoryId = p.CategoryId,
                CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty,
                CategorySlug = p.Category != null ? p.Category.Slug : null,
                Language = p.Language,
                PublicationYear = p.PublicationYear
            })
            .ToListAsync();
    }

    public async Task<List<ProductDto>> GetRelatedProductsAsync(int categoryId, int excludeProductId, int count = 4)
    {
        return await _unitOfWork.Products.Query()
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.CategoryId == categoryId && p.ProductId != excludeProductId)
            .OrderByDescending(p => p.Rating)
            .Take(count)
            .Select(p => new ProductDto
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                Author = p.Author,
                Translator = p.Translator,
                Publisher = p.Publisher,
                BindingFormat = p.BindingFormat,
                ISBN = p.ISBN,
                Pages = p.Pages,
                Rating = p.Rating,
                ReviewCount = p.ReviewCount,
                Badge = p.Badge,
                Description = p.Description,
                EditorialQuote = p.EditorialQuote,
                ReaderReviewQuote = p.ReaderReviewQuote,
                IsSignedCopy = p.IsSignedCopy,
                IsFeatured = p.IsFeatured,
                Price = p.Price,
                Quantity = p.Quantity,
                ImageURL = p.ImageURL,
                CategoryId = p.CategoryId,
                CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty,
                CategorySlug = p.Category != null ? p.Category.Slug : null,
                Language = p.Language,
                PublicationYear = p.PublicationYear
            })
            .ToListAsync();
    }

    public async Task<List<CategoryDto>> GetCategoriesAsync()
    {
        return await _unitOfWork.Categories.Query()
            .AsNoTracking()
            .Select(c => new CategoryDto
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                Slug = c.Slug,
                Description = c.Description,
                IconClass = c.IconClass,
                ProductCount = c.Products.Count
            })
            .ToListAsync();
    }

    public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
    {
        var category = await _unitOfWork.Categories.Query()
            .AsNoTracking()
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.CategoryId == id);

        if (category == null) return null;

        return new CategoryDto
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            Slug = category.Slug,
            Description = category.Description,
            IconClass = category.IconClass,
            ProductCount = category.Products.Count
        };
    }

    public async Task<int> CreateProductAsync(Product product)
    {
        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();
        return product.ProductId;
    }

    public async Task UpdateProductAsync(Product product)
    {
        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteProductAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product != null)
        {
            _unitOfWork.Products.Remove(product);
            await _unitOfWork.SaveChangesAsync();
        }
    }

    public async Task<int> CreateCategoryAsync(Category category)
    {
        await _unitOfWork.Categories.AddAsync(category);
        await _unitOfWork.SaveChangesAsync();
        return category.CategoryId;
    }

    public async Task UpdateCategoryAsync(Category category)
    {
        _unitOfWork.Categories.Update(category);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteCategoryAsync(int id)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category != null)
        {
            _unitOfWork.Categories.Remove(category);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
