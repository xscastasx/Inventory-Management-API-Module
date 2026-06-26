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
            var response = await _service.CreateProductAsync(dto);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        /// <summary>
        /// Gets all products with filters, sorting and pagination
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] ProductQueryDTO query)
        {
            var result = await _service.GetProductsAsync(query);
            return Ok(ApiResponse<PagedResponse<ProductReadDTO>>.Ok(result));
        }

        /// <summary>
        /// Gets product by ID
        /// </summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var dto = await _service.GetProductByIdAsync(id);
            if (dto is null)
                return NotFound(ApiResponse<ProductReadDTO>.Fail("Product not found."));

            return Ok(ApiResponse<ProductReadDTO>.Ok(dto));
        }


        /// <summary>
        /// Gets a product by a search query
        /// </summary>
        /// <param name="query"></param>
        /// <returns>A product if it exists, otherwise null</returns>

        [HttpGet("search")]
        public async Task<IActionResult> SearchAsync([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest(ApiResponse<List<ProductReadDTO>>.Fail("Query cannot be empty."));

            var dtoList = await _service.SearchProductsAsync(query);

            if (dtoList.Count == 0)
                return NotFound(ApiResponse<List<ProductReadDTO>>.Fail("No products match your search."));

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

            return Ok(ApiResponse<ProductReadDTO>.Ok(updated));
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
