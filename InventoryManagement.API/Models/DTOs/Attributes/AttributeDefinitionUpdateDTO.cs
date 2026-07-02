using InventoryManagement.API.Interfaces;

namespace InventoryManagement.API.Models.DTOs.Attributes
{
    public class AttributeDefinitionUpdateDTO : IHasNameUpdate
    {
        public int Id { get; }
        public string? Name { get; set; }
        public string? DataType { get; set; }
        public bool? IsRequired {  get; set; }
        public int ProductTypeId { get; set; }
    }
}
