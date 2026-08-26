using InventoryManagement.API.Interfaces.Auth;
using InventoryManagement.API.Interfaces.Categories;
using InventoryManagement.API.Models;


namespace InventoryManagement.API.Factory
{
    /// <summary>
    /// Factory for Category
    /// </summary>
    public class CategoryFactory : ICategoryFactory
    {
        #region Fields
        private readonly ITenantContext _tenant;
        #endregion

        #region Constructor
        public CategoryFactory(ITenantContext tenant)
        {
            _tenant = tenant;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Method for creating a Category
        /// </summary>
        /// <param name="dto"></param>
        /// <returns>A Category</returns>
        public Category Create(CategoryCreateDTO dto)
        {
            return new Category
            {
                Name = dto.Name,
                ClientId = _tenant.ClientId
            };
        }
        #endregion
    }
}
