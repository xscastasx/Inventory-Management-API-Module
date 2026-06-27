using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models;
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
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(ApiResponse<CategoryReadDTO>.Fail("Category name is required."));

            var category = await _service.CreateAsync(dto.Name);

            if (category is null)
                return Conflict(ApiResponse<CategoryReadDTO>.Fail("A category with this name already exists."));

            var dtoRead = new CategoryReadDTO { Id = category.Id, Name = category.Name };

            return Ok(ApiResponse<CategoryReadDTO>.Ok(dtoRead));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _service.GetCategoriesAsync();

            return Ok(ApiResponse<List<CategoryReadDTO>>.Ok(categories));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var dto = await _service.GetCategoryByIdAsync(id);

            if (dto is null)
                return NotFound(ApiResponse<CategoryReadDTO>.Fail("Category not found.")); //raw String

            return Ok(ApiResponse<CategoryReadDTO>.Ok(dto));
        }

        
    }
}
