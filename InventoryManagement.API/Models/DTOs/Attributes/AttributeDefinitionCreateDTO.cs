using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Models.DTOs.Attributes
{
    public class AttributeDefinitionCreateDTO
    {
        public string Name { get; set; } = string.Empty;
        public string DataType { get; set; }   // String for UI, later gets mapped
        public bool IsRequired { get; set; }
        public int ProductTypeId { get; set; }

        public List<string>? Options { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public string? Unit { get; set; }
    }

}
