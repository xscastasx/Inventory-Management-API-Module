using InventoryManagement.API.Models.DTOs.Attributes;
using InventoryManagement.API.Models.DTOs.ProductType;

namespace InventoryManagement.API.Models.DTOs.Search
{
    public class SearchResponse
    {
        public List<CategoryReadDTO> Categories { get; set; } = new();
        public List<ProductTypeReadDTO> ProductTypes { get; set; } = new();
        public List<AttributeDefinitionReadDTO> AttributeDefinitions { get; set; } = new();
        public List<ProductReadDTO> Products { get; set; } = new();
        public List<AttributeReadDTO> AttributeValues { get; set; } = new();

        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}
