using InventoryManagement.API.Models;
using InventoryManagement.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers
{
    [ApiController]
    [Route("categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly CategoryService _service;

        public CategoriesController(CategoryService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _service.GetAllAsync();

            var dtoList = categories
                .Select(c => new CategoryReadDTO { Id = c.Id, Name = c.Name })
                .ToList();

            return Ok(ApiResponse<List<CategoryReadDTO>>.Ok(dtoList));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _service.GetByIdAsync(id);

            if (category is null)
                return NotFound(ApiResponse<CategoryReadDTO>.Fail("Category not found.")); //raw String

            var dto = new CategoryReadDTO { Id = category.Id, Name = category.Name }; //This should be mapped

            return Ok(ApiResponse<CategoryReadDTO>.Ok(dto));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CategoryCreateDTO dto) //DTO to Entity
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(ApiResponse<CategoryReadDTO>.Fail("Category name is required.")); //Raw String

            var category = await _service.CreateAsync(dto.Name);

            if (category is null) 
                return Conflict(ApiResponse<CategoryReadDTO>.Fail("A category with this name already exists.")); //Raw String

            var dtoRead = new CategoryReadDTO { Id = category.Id, Name = category.Name }; //This should be mapped

            return Ok(ApiResponse<CategoryReadDTO>.Ok(dtoRead));
        }
    }
}
