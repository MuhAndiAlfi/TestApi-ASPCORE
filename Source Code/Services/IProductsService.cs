using Test_Api.Models;

namespace Test_Api.Services
{
    public interface IProductsService
    {
        Task<object> GetProductsAsync(string? search, string? category, int page, int limit);
        Task<Product?> GetProductByIdAsync(int id);
        Task<(bool IsSuccess, string? ErrorMessage, Product? Data)> CreateProductAsync(Product product, string userName, string userId);
        Task<(bool IsSuccess, string? ErrorMessage, Product? Data)> UpdateProductAsync(int id, Product updatedProduct, string userName, string userId);
        Task<bool> DeleteProductAsync(int id);
    }
}
