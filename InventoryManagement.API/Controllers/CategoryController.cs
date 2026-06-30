using InventoryManagement.API.Interfaces.Categories;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.DTOs.Categories;
using InventoryManagement.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers
{
    [ApiController]
    [Route("categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoriesController(ICategoryService service)
        {
            _service = service; //Injecting the Category Service (via the ICategoryService interface)
        }
        /// <summary>
        /// Endpoint for creating a "Category"
        /// </summary>
        /// <param name="dto"></param>
        /// <returns>An ApiResponse(CategoryReadDTO)</returns>
        [HttpPost]
        public async Task<IActionResult> Create(CategoryCreateDTO dto)
        {
            var response = await _service.CreateAsync(dto); //Variable of type ApiResponse<CategoryReadDTO>

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }
        /// <summary>
        /// Endpoint for Reading ALL Categories
        /// </summary>
        /// <returns>An ApiResponse(List(CategoryReadDTO))</returns>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _service.GetCategoriesAsync(); //Variable of type ApiResponse<List<CategoryReadDTO>>

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }
        /// <summary>
        /// Endpoint for Reading a category by it's ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns>An ApiResponse(CategoryReadDTO)</returns>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _service.GetCategoryByIdAsync(id); //Variable of type ApiResponse<CategoryReadDTO>

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }
        /// <summary>
        /// Endpoint for Updating a Category with a given ID and Optional fields
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns>An ApiResponse(CategoryReadDTO)</returns>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] CategoryUpdateDTO dto)
        {
            var response = await _service.UpdateCategoryAsync(id, dto); //Variable of type ApiResponse<CategoryReadDTO>

            if (!response.Success)
                return NotFound(response);

            return Ok(response);

        }
        /// <summary>
        /// Endpoint for Deleating a category
        /// </summary>
        /// <param name="id"></param>
        /// <returns>An ApiResponse(bool)</returns>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var response = await _service.DeleteCategoryAsync(id); //Variable of type ApiResponse<bool>

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }
        
    }
}
