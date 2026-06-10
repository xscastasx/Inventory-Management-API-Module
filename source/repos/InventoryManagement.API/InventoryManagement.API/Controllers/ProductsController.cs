using InventoryManagement.API.Domain;
using InventoryManagement.API.Models;
using InventoryManagement.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers
{
    [ApiController]
    [Route("products")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _service;

        public ProductsController(ProductService service)
        {
            _service = service;
        }

        /// <summary>
        /// Gets all products with filters, sorting and pagination
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] ProductQueryDTO query)
        {
            var result = await _service.GetProductsAsync(query);
            return Ok(result);
        }


        /// <summary>
        /// Gets product by ID
        /// </summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _service.GetProductByIdAsync(id);
            if (product is null)
                return NotFound(ApiResponse<ProductReadDTO>.Fail("Product not found."));

            var dto = ProductMapper.ToReadDTO(product);
            return Ok(ApiResponse<ProductReadDTO>.Ok(dto));
        }

        /// <summary>
        /// Gets a product by a search query
        /// </summary>
        /// <param name="query"></param>
        /// <returns>A product if it exists, otherwise null</returns>

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest(ApiResponse<List<ProductReadDTO>>.Fail("Query cannot be empty."));

            var results = await _service.SearchProductsAsync(query);

            if (results.Count == 0)
                return NotFound(ApiResponse<List<ProductReadDTO>>.Fail("No products match your search."));

            var dtoList = results
                .Select(ProductMapper.ToReadDTO)
                .ToList();

            return Ok(ApiResponse<List<ProductReadDTO>>.Ok(dtoList));
        }

        /// <summary>
        /// Add product to inventory
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateProduct(ProductCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<ProductReadDTO>.Fail("Invalid product data."));

            var product = await _service.CreateProductAsync(dto);

            if (product is null)
                return Conflict(ApiResponse<ProductReadDTO>.Fail("A product with this name already exists."));

            var dtoRead = ProductMapper.ToReadDTO(product);
            return Ok(ApiResponse<ProductReadDTO>.Ok(dtoRead));
        }

        /// <summary>
        /// Updates product in inventory
        /// </summary>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, ProductUpdateDTO dto)
        {
            var updated = await _service.UpdateProductAsync(id, dto);

            if (updated is null)
                return NotFound(ApiResponse<ProductReadDTO>.Fail("Product not found."));

            var dtoRead = ProductMapper.ToReadDTO(updated);
            return Ok(ApiResponse<ProductReadDTO>.Ok(dtoRead));
        }

        /// <summary>
        /// Removes product from inventory
        /// </summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteById(int id)
        {
            var success = await _service.DeleteProductAsync(id);

            if (!success)
                return NotFound(ApiResponse<string>.Fail("Product not found."));

            return Ok(ApiResponse<string>.Ok("Product deleted successfully."));
        }
    }
}
