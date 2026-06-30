using InventoryManagement.API.Interfaces.ProductTypes;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.DTOs.ProductType;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers
{
    [ApiController]
    [Route("product-types")]
    public class ProductTypeController : ControllerBase
    {
        private readonly IProductTypeService _service;

        public ProductTypeController(IProductTypeService service)
        {
            _service = service;
        }

        /// <summary>
        /// Endpoint for creating a ProductType
        /// </summary>
        /// <param name="dto"></param>
        /// <returns>An ApiResponse(ProductTypeReadDTO)</returns>
        [HttpPost]
        public async Task<IActionResult> Create(ProductTypeCreateDTO dto)
        {
            var response = await _service.CreateProductTypeAsync(dto);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        /// <summary>
        /// Endpoint for reading all ProductTypes
        /// </summary>
        /// <returns>An ApiResponse(List(ProductTypeReadDTO))</returns>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _service.GetAllProductTypesAsync();

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        /// <summary>
        /// Endpoint for reading a ProductType bu it's Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>An ApiResponse(ProductTypeReadDTO)</returns>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _service.GetProductTypeByIdAsync(id);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        /// <summary>
        /// Endpoint for updating a ProductType
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns>An ApiResponse(ProductTypeReadDTO)</returns>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductTypeUpdateDTO dto)
        {
            var response = await _service.GetAllProductTypesAsync();

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        /// <summary>
        /// Endpoint for deleting a ProductType
        /// </summary>
        /// <param name="id"></param>
        /// <returns>An ApiResponse(bool)</returns>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _service.GetAllProductTypesAsync();

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }
    }
}