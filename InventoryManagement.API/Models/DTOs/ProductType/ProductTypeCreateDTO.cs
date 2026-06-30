namespace InventoryManagement.API.Models
{
    public class ProductTypeCreateDTO //DTO for Creating a Product Type
    {
        public string Name { get; set; } = string.Empty; 
        public int CategoryId { get; set; }
    }
}
