using InventoryManagement.API.Interfaces.Auth;
using InventoryManagement.API.Interfaces.Categories;
using InventoryManagement.API.Models;


namespace InventoryManagement.API.Factory
{
    public class CategoryFactory : ICategoryFactory
    {
        private readonly ITenantContext _tenant;
        public CategoryFactory(ITenantContext tenant)
        {
            _tenant = tenant;
        }

        public Category Create(CategoryCreateDTO dto) //Factory for handling categories creation
        {
            return new Category
            {
                Name = dto.Name,
                ClientId = _tenant.ClientId
            };
        }
    }
}
