namespace InventoryManagement.API.Models
{
    public class ProductTypeCreateDTO //DTO for Creating a Product Type, only string as the attributes are handled somewhere else
    {
        public string Name { get; set; } = string.Empty;
        public int CategoryId { get; set; };
    }
}
