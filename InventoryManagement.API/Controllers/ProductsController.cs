using InventoryManagement.API.Interfaces.Products;
using InventoryManagement.API.Models;
using InventoryManagement.API.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers
{
    [ApiController]
    [Route("products")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        /// <summary>
        /// Endpoint to Create a Product
        /// </summary>
        /// <param name="dto"></param>
        /// <returns>Result(ProductReadDTO)</returns>
        [HttpPost]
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
        /*[HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var result = await _service.GetAllProductAsync();

            return result.ToActionResult();

        }*/

        /// <summary>
        /// Endpoint for reading Products, either all of them or with filters, also sorts and paginates
        /// </summary>
        /// <param name="query"></param>
        /// <returns>Result(PagedResponse(ProductReadDTO))</returns>
        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] ProductQueryDTO query)
        {
            var result = await _service.GetProductsAsync(query);

            return result.ToActionResult();

        }

        /// <summary>
        /// Endpoint for Reading a Product by its Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Result(ProductReadDTO)</returns>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetProductByIdAsync(id);

            return result.ToActionResult();

        }


        /// <summary>
        /// Gets a product by a search query
        /// </summary>
        /// <param name="query"></param>
        /// <returns>Result(List(ProducrReadDTO))</returns>

        /*[HttpGet("search")]
        public async Task<IActionResult> SearchAsync([FromQuery] string query)
        {
            var result = await _service.SearchProductsAsync(query);

            return result.ToActionResult();

        }*/

        /// <summary>
        /// Endpoint for Updating a Product 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns>Result(ProductReadDTO)</returns>
        [HttpPut("{id:int}")]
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
        public async Task<IActionResult> DeleteById(int id)
        {
            var result = await _service.DeleteProductAsync(id);

            return result.ToActionResult();
        }
    }
}
