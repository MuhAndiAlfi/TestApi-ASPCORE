using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Test_Api.Models;
using Test_Api.Services;

namespace Test_Api.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductsService _productsService;

        public ProductsController(IProductsService productsService)
        {
            _productsService = productsService;
        }

        // A. GET /api/products
        [HttpGet]
        public async Task<IActionResult> GetProducts(
            [FromQuery] string? search,
            [FromQuery] string? category,
            [FromQuery] int page = 1,
            [FromQuery] int limit = 10)
        {
            var result = await _productsService.GetProductsAsync(search, category, page, limit);
            return Ok(result);
        }

        // B. GET /api/products/:id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _productsService.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound(new { error = "Product not found" });
            }
            return Ok(product);
        }

        // C. POST /api/products
        [HttpPost]
        [Authorize]
        [EnableRateLimiting("Fixed5Sec")]
        public async Task<IActionResult> CreateProduct([FromBody] Product product)
        {
            var identity = HttpContext.User.Identity as System.Security.Claims.ClaimsIdentity;
            var userName = identity?.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value ?? "Admin";
            var userId = identity?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0";

            var result = await _productsService.CreateProductAsync(product, userName, userId);
            
            if (!result.IsSuccess)
            {
                return BadRequest(new { error = result.ErrorMessage });
            }

            return CreatedAtAction(nameof(GetProduct), new { id = result.Data!.Id }, result.Data);
        }

        // D. PUT /api/products/:id
        [HttpPut("{id}")]
        [Authorize]
        [EnableRateLimiting("Fixed5Sec")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product updatedProduct)
        {
            var identity = HttpContext.User.Identity as System.Security.Claims.ClaimsIdentity;
            var userName = identity?.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value ?? "";
            var userId = identity?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "";

            var result = await _productsService.UpdateProductAsync(id, updatedProduct, userName, userId);
            
            if (!result.IsSuccess)
            {
                return NotFound(new { error = result.ErrorMessage });
            }

            return Ok(result.Data);
        }

        // E. DELETE /api/products/:id
        [HttpDelete("{id}")]
        [Authorize]
        [EnableRateLimiting("Fixed5Sec")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var isSuccess = await _productsService.DeleteProductAsync(id);
            if (!isSuccess)
            {
                return NotFound(new { error = "Product not found" });
            }

            return Ok(new { message = "Product deleted successfully" });
        }
    }
}
