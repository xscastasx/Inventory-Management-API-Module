using InventoryManagement.API.Extensions;
using InventoryManagement.API.Interfaces.Categories;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.DTOs.Categories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers
{
    [ApiController]
    [Route("api/categories")]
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
        /// <returns>A Result(CategoryReadDTO)</returns>
        [HttpPost]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> Create(CategoryCreateDTO dto)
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
        /// Endpoint for Reading ALL Categories
        /// </summary>
        /// <returns>A Resui(List(CategoryReadDTO))</returns>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetCategoriesAsync(); //Variable of type ApiResponse<List<CategoryReadDTO>>

            return result.ToActionResult();
        }
        /// <summary>
        /// Endpoint for Reading a category by it's ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns>A Resui(CategoryReadDTO)</returns>
        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetCategoryByIdAsync(id); //Variable of type ApiResponse<CategoryReadDTO>

            return result.ToActionResult();
        }
        /// <summary>
        /// Endpoint for Updating a Category with a given ID and Optional fields
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns>A Resui(CategoryReadDTO)</returns>
        [HttpPut("{id:int}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] CategoryUpdateDTO dto)
        {
            var result = await _service.UpdateCategoryAsync(id, dto); //Variable of type ApiResponse<CategoryReadDTO>

            return result.ToActionResult();

        }
        /// <summary>
        /// Endpoint for Deleating a category
        /// </summary>
        /// <param name="id"></param>
        /// <returns>A Resui(bool)</returns>
        [HttpDelete("{id:int}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var result = await _service.DeleteCategoryAsync(id); //Variable of type ApiResponse<bool>

            return result.ToActionResult();
        }
        
    }
}
