using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models;

namespace InventoryManagement.API.Factory
{
    public class CategoryFactory : ICategoryFactory
    {
        public Category Create(CategoryCreateDTO dto)
        {
            return new Category
            {
                Name = dto.Name
            };
        }
    }
}
