using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.DTOs.Attributes;
using InventoryManagement.API.Mappers;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttributeDefinitionController : ControllerBase
    {
        private readonly IAttributeDefinitionService _service;

        public AttributeDefinitionController(IAttributeDefinitionService service)
        {
            _service = service;
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AttributeDefinitionCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.Fail("Invalid attribute definition data."));

            var result = await _service.CreateAsync(dto);

            if (result is null)
                return BadRequest(ApiResponse<object>.Fail("Invalid ProductType or duplicate attribute name."));

            var dtoRead = AttributeDefinitionMapper.ToReadDTO(result);
            return Ok(ApiResponse<object>.Ok(dtoRead));
        }

        // GET BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var def = await _service.GetByIdAsync(id);

            if (def is null)
                return NotFound(ApiResponse<object>.Fail("Attribute definition not found."));

            var dto = AttributeDefinitionMapper.ToReadDTO(def);
            return Ok(ApiResponse<object>.Ok(dto));
        }

        // GET ALL FOR PRODUCT TYPE
        [HttpGet("product-type/{productTypeId:int}")]
        public async Task<IActionResult> GetByProductType(int productTypeId)
        {
            var defs = await _service.GetByProductTypeAsync(productTypeId);

            var dtoList = AttributeDefinitionMapper.ToReadDTOList(defs);

            return Ok(ApiResponse<object>.Ok(dtoList));
        }

        // UPDATE
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] AttributeDefinitionUpdateDTO dto)
        {
            var updated = await _service.UpdateAsync(id, dto);

            if (updated is null)
                return BadRequest(ApiResponse<object>.Fail("Invalid update. Attribute may not exist or name already taken."));

            var dtoRead = AttributeDefinitionMapper.ToReadDTO(updated);
            return Ok(ApiResponse<object>.Ok(dtoRead));
        }

        // DELETE
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);

            if (!success)
                return BadRequest(ApiResponse<string>.Fail("Cannot delete attribute definition. It may not exist or is in use."));

            return Ok(ApiResponse<string>.Ok("Attribute definition deleted successfully."));
        }
    }
}
