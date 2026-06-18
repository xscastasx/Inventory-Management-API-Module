using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Mappers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        /// <summary>
        /// Add product to database
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateProduct(ProductCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<ProductReadDTO>.Fail("Invalid product data."));

            var result = await _service.CreateProductAsync(dto);

            // 1. Validation failed (Category missing, ProductType missing, no definitions, etc.)
            if (!result.Validation.IsValid)
                return BadRequest(ApiResponse<ProductReadDTO>.Fail(result.Validation.Errors));

            // 2. Business rule failed (duplicate name, etc.)
            if (result.Product is null)
                return Conflict(ApiResponse<ProductReadDTO>.Fail("A product with this name already exists."));

            // 3. Success
            var dtoRead = ProductMapper.ToReadDTO(result.Product);
            return Ok(ApiResponse<ProductReadDTO>.Ok(dtoRead));
        }

        /// <summary>
        /// Gets all products with filters, sorting and pagination
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] ProductQueryDTO query) //DTO to Entity
        {
            var result = await _service.GetProductsAsync(query);
            return Ok(ApiResponse<PagedResponse<ProductReadDTO>>.Ok(
    new PagedResponse<ProductReadDTO>
    {
        Items = result.Items.Select(ProductMapper.ToReadDTO).ToList(),
        TotalCount = result.TotalCount,
        Page = result.Page,
        PageSize = result.PageSize,
        TotalPages = result.TotalPages
    }
));

        }

        /// <summary>
        /// Gets product by ID
        /// </summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _service.GetProductByIdAsync(id);
            if (product is null)
                return NotFound(ApiResponse<ProductReadDTO>.Fail("Product not found.")); //Raw String

            var dto = ProductMapper.ToReadDTO(product); //Entity to DTO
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
                return BadRequest(ApiResponse<List<ProductReadDTO>>.Fail("Query cannot be empty.")); //Raw String

            var results = await _service.SearchProductsAsync(query);

            if (results.Count == 0)
                return NotFound(ApiResponse<List<ProductReadDTO>>.Fail("No products match your search.")); //Raw String

            var dtoList = results
                .Select(ProductMapper.ToReadDTO) //Entity to DTO
                .ToList();

            return Ok(ApiResponse<List<ProductReadDTO>>.Ok(dtoList));
        }

        /// <summary>
        /// Updates product in inventory
        /// </summary>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, ProductUpdateDTO dto) //DTO to Entity
        {
            var updated = await _service.UpdateProductAsync(id, dto);

            if (updated is null)
                return NotFound(ApiResponse<ProductReadDTO>.Fail("Product not found.")); //Raw String

            var dtoRead = ProductMapper.ToReadDTO(updated); //Entity to DTO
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
                return BadRequest(ApiResponse<string>.Fail("Cannot delete product. It may not exist or still has stock."));

            return Ok(ApiResponse<string>.Ok("Product deleted successfully.")); //Raw String
        }
    }
}
