using Bookito.BLL.DTOs;
using Bookito.Domain.Entities;

namespace Bookito.BLL.Services.Interfaces;

public interface ICatalogService
{
    Task<PagedResult<ProductDto>> GetProductsAsync(CatalogFilterParams filterParams);
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<List<ProductDto>> GetFeaturedProductsAsync(int count = 8);
    Task<List<ProductDto>> GetRelatedProductsAsync(int categoryId, int excludeProductId, int count = 4);
    Task<List<CategoryDto>> GetCategoriesAsync();
    Task<CategoryDto?> GetCategoryByIdAsync(int id);

    // Admin CRUD Operations
    Task<int> CreateProductAsync(Product product);
    Task UpdateProductAsync(Product product);
    Task DeleteProductAsync(int id);

    Task<int> CreateCategoryAsync(Category category);
    Task UpdateCategoryAsync(Category category);
    Task DeleteCategoryAsync(int id);
}
