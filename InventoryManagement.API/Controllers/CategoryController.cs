using InventoryManagement.API.Interfaces;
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
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CategoryCreateDTO dto)
        {
            var response = await _service.CreateAsync(dto);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _service.GetCategoriesAsync();

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _service.GetCategoryByIdAsync(id);

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCategory(int id, CategoryUpdateDTO dto)
        {
            var response = await _service.UpdateCategoryAsync(id, dto);

            if (!response.Success)
                return NotFound(response);

            return Ok(response);

        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var response = await _service.DeleteCategoryAsync(id);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }
        
    }
}
