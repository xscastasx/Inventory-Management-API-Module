using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Models.DTOs.ProductType;

public class ProductTypeReadDTO //DTO for Reading a Product Type
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;

    public List<AttributeDefinitionReadDTO> Attributes { get; set; } = new();
}
