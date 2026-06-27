using InventoryManagement.API.Models;

namespace InventoryManagement.API.Mappers
{
    public static class CategoryMapper
    {
        public static CategoryReadDTO ToReadDTO (Category c)
        {
            return new CategoryReadDTO
            {
                Id = c.Id,
                Name = c.Name,
            };
        }
    }
}
