using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models;

namespace InventoryManagement.API.Factory
{
    public class CategoryFactory : ICategoryFactory
    {
        public Category Create(CategoryCreateDTO dto)
        {
            var category = new Category
            {
                Name = dto.Name
            };

            return category;
        }
    }
}
