namespace InventoryManagement.API.Models.Domain
{
    public class AttributeValuesCreationModel
    {
        public Product Product { get; init; }
        public List<AttributeValueDTO> Dtos { get; init; }
    }

}
