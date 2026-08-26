using InventoryManagement.API.Interfaces.Products;
using InventoryManagement.API.Models;
using InventoryManagement.API.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace InventoryManagement.API.Controllers
{
    /// <summary>
    /// Controller for Products
    /// </summary>
    [ApiController]
    [Route("api/products")]
    public class ProductController : ControllerBase
    {
        #region Fields
        private readonly IProductService _service;
        #endregion

        #region Constructor
        public ProductController(IProductService service)
        {
            _service = service;
        }
        #endregion

        #region Endpoints
        /// <summary>
        /// Endpoint to Create a Product
        /// </summary>
        /// <param name="dto"></param>
        /// <returns>Result.ProductReadDTO</returns>
        [HttpPost]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> CreateProduct(ProductCreateDTO dto)
        {
            var result = await _service.CreateProductAsync(dto);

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
        /// Endpoint for reading all Products
        /// </summary>
        /// <returns>Result(ProductReadDTO)</returns>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllProducts()
        {
            var result = await _service.GetAllProductAsync();

            return result.ToActionResult();

        }

        /// <summary>
        /// Endpoint for Reading a Product by its Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Result(ProductReadDTO)</returns>
        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetProductByIdAsync(id);

            return result.ToActionResult();

        }

        /// <summary>
        /// Endpoint for Updating a Product 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns>Result(ProductReadDTO)</returns>
        [HttpPut("{id:int}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> Update(int id, ProductUpdateDTO dto) //DTO to Entity
        {
            var result = await _service.UpdateProductAsync(id, dto);

            return result.ToActionResult();

        }

        /// <summary>
        /// Endpoint for Deleating a Product
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Result(bool)</returns>
        [HttpDelete("{id:int}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> DeleteById(int id)
        {
            var result = await _service.DeleteProductAsync(id);

            return result.ToActionResult();
        }
        #endregion
    }
}
