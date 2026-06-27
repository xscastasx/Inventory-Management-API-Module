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
            var response = await _service.CreateAsync(dto);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        // GET BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _service.GetByIdAsync(id);

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }

        // GET ALL FOR PRODUCT TYPE
        [HttpGet("product-type/{productTypeId:int}")]
        public async Task<IActionResult> GetByProductType(int productTypeId)
        {
            var response = await _service.GetByProductTypeAsync(productTypeId);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        // UPDATE
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] AttributeDefinitionUpdateDTO dto)
        {
            var response = await _service.UpdateAsync(id, dto);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        // DELETE
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _service.DeleteAsync(id);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }
    }
}
