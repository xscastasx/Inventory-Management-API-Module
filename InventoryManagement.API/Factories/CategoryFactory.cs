using InventoryManagement.API.Interfaces.Categories;
using InventoryManagement.API.Models;


namespace InventoryManagement.API.Factory
{
    public class CategoryFactory : ICategoryFactory
    {
        public Category Create(CategoryCreateDTO dto) //Factory for handling categories creation
        {
            return new Category
            {
                Name = dto.Name
            };
        }
    }
}
