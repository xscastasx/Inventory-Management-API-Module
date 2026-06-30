using InventoryManagement.API.Models;
using InventoryManagement.API.Models.DTOs.Attributes;
using InventoryManagement.API.Mappers;
using Microsoft.AspNetCore.Mvc;
using InventoryManagement.API.Interfaces.AttributeDefinitions;

namespace InventoryManagement.API.Controllers
{
    [ApiController]
    [Route("Attribute-Definition")]
    public class AttributeDefinitionController : ControllerBase
    {
        private readonly IAttributeDefinitionService _service;

        public AttributeDefinitionController(IAttributeDefinitionService service)
        {
            _service = service;
        }

        /// <summary>
        /// Endpoint for Creating an AttributeDefinition        
        /// </summary>
        /// <param name="dto"></param>
        /// <returns>ApiResponse(AttributeDefinitionReadDTO)</returns>
        [HttpPost]
        public async Task<IActionResult> Create(AttributeDefinitionCreateDTO dto)
        {
            var response = await _service.CreateAsync(dto);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        /// <summary>
        /// Endpoint for Reading the AttributeDefinition by it's Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>ApiResponse(AttributeDefinitionReadDTO)</returns>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _service.GetByIdAsync(id);

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }

        /// <summary>
        /// Endpoint for Reading ALL the AttributeDefinitions for a given ProductType
        /// </summary>
        /// <param name="productTypeId"></param>
        /// <returns>ApiResponse(List(AtrributeDefinitionReadDTO))</returns>
        [HttpGet("product-type/{productTypeId:int}")]
        public async Task<IActionResult> GetByProductType(int productTypeId)
        {
            var response = await _service.GetByProductTypeAsync(productTypeId);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        /// <summary>
        /// Endpoint for Updating an AttributeDefinition
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns>ApiResponse(AttributeDefinitionReadDTO)</returns>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] AttributeDefinitionUpdateDTO dto)
        {
            var response = await _service.UpdateAsync(id, dto);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        /// <summary>
        /// Endpoint for deleting an AttributeDefinition
        /// </summary>
        /// <param name="id"></param>
        /// <returns>ApiResponse(bool)</returns>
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
