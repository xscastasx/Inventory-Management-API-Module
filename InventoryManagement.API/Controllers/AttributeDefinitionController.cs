using InventoryManagement.API.Mappers;
using InventoryManagement.API.Models.DTOs.Attributes;
using InventoryManagement.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttributeDefinitionController : ControllerBase
    {
        private readonly AttributeDefinitionService _service;

        public AttributeDefinitionController(AttributeDefinitionService service)
        {
            _service = service;
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(AttributeDefinitionCreateDTO dto)
        {
            var result = await _service.CreateAsync(dto);

            if (result == null)
                return BadRequest("Invalid ProductTypeId or attribute name already exists.");

            return Ok(AttributeDefinitionMapper.ToDto(result));
        }

        // GET BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result == null)
                return NotFound();

            return Ok(AttributeDefinitionMapper.ToDto(result));
        }

        // LIST BY PRODUCT TYPE
        [HttpGet("product-type/{productTypeId:int}")]
        public async Task<IActionResult> GetByProductType(int productTypeId)
        {
            var list = await _service.GetByProductTypeAsync(productTypeId);

            return Ok(AttributeDefinitionMapper.ToDtoList(list));
        }

        // UPDATE
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, AttributeDefinitionUpdateDTO dto)
        {
            var result = await _service.UpdateAsync(id, dto);

            if (result == null)
                return NotFound();

            return Ok(AttributeDefinitionMapper.ToDto(result));
        }

        // DELETE
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);

            if (!success)
                return NotFound();

            return NoContent();
        }
    }
}
