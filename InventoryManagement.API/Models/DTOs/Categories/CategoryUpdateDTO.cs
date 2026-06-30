using InventoryManagement.API.Interfaces;

namespace InventoryManagement.API.Models.DTOs.Categories
{
    public class CategoryUpdateDTO : IHasNameUpdate //DTO for Updating a category
    {
        public string? Name { get; set; }

    }
}
