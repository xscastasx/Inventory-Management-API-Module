using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Search;

namespace InventoryManagement.API.Interfaces
{
    public interface ISearchService
    {
        Task<Result<PagedResponse<SearchResponse>>> SearchAsync(SearchQueryDTO dto);
    }
}
