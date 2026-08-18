using InventoryManagement.API.Extensions;
using InventoryManagement.API.Interfaces.ProductTypes;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.DTOs.ProductType;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers
{
    /// <summary>
    /// Controller for Product Type
    /// </summary>
    [ApiController]
    [Route("api/product-types")]
    public class ProductTypeController : ControllerBase
    {
        #region Fields 
        private readonly IProductTypeService _service;
        #endregion

        #region Constructors 
        public ProductTypeController(IProductTypeService service)
        {
            _service = service;
        }
        #endregion

        #region Endpoints  
        /// <summary>
        /// Endpoint for creating a ProductType
        /// </summary>
        /// <param name="dto"></param>
        /// <returns>A Result(ProductTypeReadDTO)</returns>
        [HttpPost]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> Create(ProductTypeCreateDTO dto)
        {
            var result = await _service.CreateProductTypeAsync(dto); //Variable of type ApiResponse<CategoryReadDTO>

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
        /// Endpoint for reading all ProductTypes
        /// </summary>
        /// <returns>A Result(List(ProductTypeReadDTO))</returns>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllProductTypesAsync();

            return result.ToActionResult();
        }

        /// <summary>
        /// Endpoint for reading a ProductType bu it's Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>A Result(ProductTypeReadDTO)</returns>
        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetProductTypeByIdAsync(id);

            return result.ToActionResult();
        }

        /// <summary>
        /// Endpoint for updating a ProductType
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns>A Result(ProductTypeReadDTO)</returns>
        [HttpPut("{id:int}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductTypeUpdateDTO dto)
        {
            var result = await _service.UpdateProductTypeAsync(id, dto);

            return result.ToActionResult();
        }

        /// <summary>
        /// Endpoint for deleting a ProductType
        /// </summary>
        /// <param name="id"></param>
        /// <returns>A Result(bool)</returns>
        [HttpDelete("{id:int}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteProductTypeAsync(id);

            return result.ToActionResult();
        }
        #endregion
    }
}