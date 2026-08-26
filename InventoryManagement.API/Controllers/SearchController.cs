using InventoryManagement.API.Extensions;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.DTOs.Search;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers
{
    /// <summary>
    /// Controller for Search
    /// </summary>
    [ApiController]
    [Route("api/search")]
    public class SearchController : ControllerBase
    {
        #region Fields
        private readonly ISearchService _service;
        #endregion

        #region Constructor
        public SearchController(ISearchService searchService)
        {
            _service = searchService;
        }
        #endregion

        #region Endpoints
        /// <summary>
        /// Performs a multi-entity search across Categories, ProductTypes,
        /// AttributeDefinitions, Products, and AttributeValues.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns>Result.T</returns> 
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Search([FromQuery] SearchQueryDTO dto)
        {
            if (dto is null)
                return BadRequest("Search parameters are required.");

            var result = await _service.SearchAsync(dto);

            return result.ToActionResult();
        }
        #endregion
    }
}
