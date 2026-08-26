using InventoryManagement.API.Extensions;
using InventoryManagement.API.Interfaces.AttributeDefinitions;
using InventoryManagement.API.Models.DTOs.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers
{
    /// <summary>
    /// Controller for Attribute Definition
    /// </summary>
    [ApiController]
    [Route("api/attribute-definitions")]
    public class AttributeDefinitionController : ControllerBase
    {
        #region Fields 
        private readonly IAttributeDefinitionService _service;
        #endregion

        #region Constructor 
        public AttributeDefinitionController(IAttributeDefinitionService service)
        {
            _service = service;
        }
        #endregion

        #region Endpoints 
        /// <summary>
        /// Endpoint for Creating an AttributeDefinition        
        /// </summary>
        /// <param name="dto"></param>
        /// <returns>An ActionResult</returns>
        [HttpPost]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> Create(AttributeDefinitionCreateDTO dto)
        {
            var result = await _service.CreateAsync(dto);

            if (result.IsSuccess)
            {
                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.Value.Id },
                    result.Value
                );
            }

            return result.ToActionResult();
        }

        /// <summary>
        /// Endpoint for Reading the AttributeDefinition by it's Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>An ActionResult</returns>
        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            return result.ToActionResult();
        }

        /// <summary>
        /// Endpoint for Reading ALL the AttributeDefinitions for a given ProductType
        /// </summary>
        /// <param name="productTypeId"></param>
        /// <returns>An ActionResult</returns>
        [HttpGet("product-type/{productTypeId:int}")]
        [Authorize]
        public async Task<IActionResult> GetByProductType(int productTypeId)
        {
            var result = await _service.GetByProductTypeAsync(productTypeId);

            return result.ToActionResult();
        }
        /// <summary>
        /// Endpoint for Reading all the Attribute Definitions with their respective Product Type
        /// </summary>
        /// <returns>An ActionResult</returns>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            return result.ToActionResult();
        }

        /// <summary>
        /// Endpoint for Updating an AttributeDefinition
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns>An ActionResult</returns>
        [HttpPut("{id:int}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> Update(int id, [FromBody] AttributeDefinitionUpdateDTO dto)
        {
            var result = await _service.UpdateAsync(id, dto);

            return result.ToActionResult();
        }

        /// <summary>
        /// Endpoint for deleting an AttributeDefinition
        /// </summary>
        /// <param name="id"></param>
        /// <returns>An ActionResult</returns>
        [HttpDelete("{id:int}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);

            return result.ToActionResult();
        }
        #endregion
    }
}
