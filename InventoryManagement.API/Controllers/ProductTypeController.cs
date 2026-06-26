using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Mappers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.ProductType;
using InventoryManagement.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductTypeController : ControllerBase //This whole controller needs refactoring
    {
        private readonly IProductTypeService _service;

        public ProductTypeController(IProductTypeService service)
        {
            _service = service;
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductTypeCreateDTO dto)
        {
            var result = await _service.CreateProductTypeAsync(dto);

            if (result is null)
                return BadRequest(ApiResponse<object>.Fail("A ProductType with this name already exists.")); //ConflictException

            return Ok(ApiResponse<object>.Ok(result)); //Needs mapper ToReadDTO
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var types = await _service.GetAllProductTypesAsync();
            return Ok(ApiResponse<object>.Ok(types));
        }

        // GET BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var type = await _service.GetProductTypeByIdAsync(id);

            if (type is null)
                return NotFound(ApiResponse<object>.Fail("ProductType not found."));

            return Ok(ApiResponse<object>.Ok(type));
        }

        // UPDATE
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductTypeUpdateDTO dto)
        {
            var updated = await _service.UpdateProductTypeAsync(id, dto);

            if (updated is null)
                return BadRequest(ApiResponse<object>.Fail("Invalid update. Name may already exist or ProductType not found."));

            return Ok(ApiResponse<object>.Ok(updated));
        }

        // DELETE
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteProductTypeAsync(id);

            if (!deleted)
                return BadRequest(ApiResponse<object>.Fail("Cannot delete ProductType. It may not exist."));

            return Ok(ApiResponse<object>.Ok("ProductType deleted successfully."));
        }
    }
}