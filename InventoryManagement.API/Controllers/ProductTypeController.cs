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
            var response = await _service.CreateProductTypeAsync(dto);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _service.GetAllProductTypesAsync();

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        // GET BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _service.GetProductTypeByIdAsync(id);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        // UPDATE
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductTypeUpdateDTO dto)
        {
            var response = await _service.GetAllProductTypesAsync();

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        // DELETE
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