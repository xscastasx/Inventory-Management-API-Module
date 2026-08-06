using InventoryManagement.API.Extensions;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.DTOs.Search;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers
{
    [ApiController]
    [Route("api/search")]
    public class SearchController : ControllerBase
    {
        private readonly ISearchService _service;

        public SearchController(ISearchService searchService)
        {
            _service = searchService;
        }

        /// <summary>
        /// Performs a multi-entity search across Categories, ProductTypes,
        /// AttributeDefinitions, Products, and AttributeValues.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns 
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Search([FromQuery] SearchQueryDTO dto)
        {
            if (dto is null)
                return BadRequest("Search parameters are required.");

            var result = await _service.SearchAsync(dto);

            return result.ToActionResult();
        }

    }
}
