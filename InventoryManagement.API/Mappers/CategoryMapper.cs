using InventoryManagement.API.Models;

namespace InventoryManagement.API.Mappers
{
    public static class CategoryMapper
    {
        public static CategoryReadDTO ToReadDTO (Category c) //Maps the Category entity created by a Factory through the Service to Controller
        {
            return new CategoryReadDTO
            {
                Id = c.Id,
                Name = c.Name,
            };
        }
    }
}
