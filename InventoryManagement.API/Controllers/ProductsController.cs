using InventoryManagement.API.Interfaces.Products;
using InventoryManagement.API.Mappers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers
{
    [ApiController]
    [Route("products")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        /// <summary>
        /// Endpoint to Create a Product
        /// </summary>
        /// <param name="dto"></param>
        /// <returns>ApiResponse(ProductReadDTO)</returns>
        [HttpPost]
        public async Task<IActionResult> CreateProduct(ProductCreateDTO dto)
        {
            var response = await _service.CreateProductAsync(dto);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        /// <summary>
        /// Endpoint for reading Products, either all of them or with filters, also sorts and paginates
        /// </summary>
        /// <param name="query"></param>
        /// <returns>ApiResponse(PagedResponse(ProductReadDTO))</returns>
        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] ProductQueryDTO query)
        {
            var response = await _service.GetProductsAsync(query);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);

        }

        /// <summary>
        /// Endpoint for Reading a Product by its Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>ApiResponse(ProductReadDTO)</returns>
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
        /// <returns>ApiResponse(List(ProducrReadDTO))</returns>

        [HttpGet("search")]
        public async Task<IActionResult> SearchAsync([FromQuery] string query)
        {
            var response = await _service.SearchProductsAsync(query);
            return response.Success ? Ok(response) : NotFound(response);

        }

        /// <summary>
        /// Endpoint for Updating a Product 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns>ApiResponse(ProductReadDTO)</returns>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, ProductUpdateDTO dto) //DTO to Entity
        {
            var response = await _service.UpdateProductAsync(id, dto);
            return response.Success ? Ok(response) : NotFound(response);

        }

        /// <summary>
        /// Endpoint for Deleating a Product
        /// </summary>
        /// <param name="id"></param>
        /// <returns>ApiResponse(bool)</returns>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteById(int id)
        {
            var response = await _service.DeleteProductAsync(id);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }
    }
}
