namespace InventoryManagement.API.Models.DTOs.Attributes
{
    public class AttributeDefinitionUpdateDTO
    {
        public string? Name { get; set; }
        public string? DataType { get; set; }
        public bool? IsRequired {  get; set; }
    }
}
