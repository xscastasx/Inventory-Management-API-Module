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
            var response = await _service.GetProductsAsync(query);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);

        }

        /// <summary>
        /// Gets product by ID
        /// </summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _service.GetProductByIdAsync(id);
            return response.Success ? Ok(response) : NotFound(response);

        }


        /// <summary>
        /// Gets a product by a search query
        /// </summary>
        /// <param name="query"></param>
        /// <returns>A product if it exists, otherwise null</returns>

        [HttpGet("search")]
        public async Task<IActionResult> SearchAsync([FromQuery] string query)
        {
            var response = await _service.SearchProductsAsync(query);
            return response.Success ? Ok(response) : NotFound(response);

        }


        /// <summary>
        /// Updates product in inventory
        /// </summary>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, ProductUpdateDTO dto) //DTO to Entity
        {
            var response = await _service.UpdateProductAsync(id, dto);
            return response.Success ? Ok(response) : NotFound(response);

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
