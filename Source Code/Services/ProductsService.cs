using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Test_Api.Data;
using Test_Api.Models;

namespace Test_Api.Services
{
    public class ProductsService : IProductsService
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;

        public ProductsService(AppDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<object> GetProductsAsync(string? search, string? category, int page, int limit)
        {
            var cacheKey = $"products_{search}_{category}_{page}_{limit}";

            if (_cache.TryGetValue(cacheKey, out object? cachedResult))
            {
                return cachedResult!;
            }

            var query = _context.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Title.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(p => p.Category == category);
            }

            var totalItems = await query.CountAsync();
            var products = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync();

            var result = new
            {
                data = products,
                total = totalItems,
                page,
                limit
            };

            _cache.Set(cacheKey, result, TimeSpan.FromSeconds(30));

            return result;
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            var cacheKey = $"product_{id}";
            if (_cache.TryGetValue(cacheKey, out Product? cachedProduct))
            {
                return cachedProduct;
            }

            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _cache.Set(cacheKey, product, TimeSpan.FromSeconds(30));
            }

            return product;
        }

        public async Task<(bool IsSuccess, string? ErrorMessage, Product? Data)> CreateProductAsync(Product product, string userName, string userId)
        {
            if (string.IsNullOrWhiteSpace(product.Title) ||
                product.Price <= 0 ||
                string.IsNullOrWhiteSpace(product.Category) ||
                product.Images == null || !product.Images.Any())
            {
                return (false, "Validation Failed! title, price, category, and images (minimal 1) are required.", null);
            }

            product.Id = 0;
            product.CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            product.UpdatedAt = product.CreatedAt;
            product.CreatedBy = userName;
            product.CreatedById = userId;
            product.UpdatedBy = userName;
            product.UpdatedById = userId;

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return (true, null, product);
        }

        public async Task<(bool IsSuccess, string? ErrorMessage, Product? Data)> UpdateProductAsync(int id, Product updatedProduct, string userName, string userId)
        {
            var existingProduct = await _context.Products.FindAsync(id);
            if (existingProduct == null)
            {
                return (false, "Product not found", null);
            }

            existingProduct.Title = updatedProduct.Title;
            existingProduct.Price = updatedProduct.Price;
            existingProduct.Description = updatedProduct.Description;
            existingProduct.Category = updatedProduct.Category;
            existingProduct.Images = updatedProduct.Images;
            existingProduct.UpdatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            existingProduct.UpdatedBy = userName;
            existingProduct.UpdatedById = userId;

            await _context.SaveChangesAsync();
            _cache.Remove($"product_{id}");

            return (true, null, existingProduct);
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return false;
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            _cache.Remove($"product_{id}");

            return true;
        }
    }
}
