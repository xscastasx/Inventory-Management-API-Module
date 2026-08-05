using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.DTOs.Search;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers
{
    [ApiController]
    [Route("api/search")]
    public class SearchController : ControllerBase
    {
        private readonly ISearchService _searchService;

        public SearchController(ISearchService searchService)
        {
            _searchService = searchService;
        }

        /// <summary>
        /// Performs a multi-entity search across Categories, ProductTypes,
        /// AttributeDefinitions, Products, and AttributeValues.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] SearchQueryDTO dto)
        {
            if (dto is null)
                return BadRequest("Search parameters are required.");

            var result = await _searchService.SearchAsync(dto);

            if (!result.IsSuccess)
                return BadRequest(result.Errors);

            return Ok(result.Value);
        }
    }
}
