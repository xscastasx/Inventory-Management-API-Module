using FluentValidation;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.Auth;
using InventoryManagement.API.Interfaces.Categories;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Categories;
using InventoryManagement.API.Models.DTOs.ProductType;


namespace InventoryManagement.API.Updaters
{
    /// <summary>
    /// Updater for Category
    /// </summary>
    public class CategoryUpdater : EntityUpdater<Category, CategoryUpdateDTO>, ICategoryUpdater
    {
        #region Constructor
        public CategoryUpdater(AppDbContext db, IValidator<CategoryUpdateDTO> validator, IMessageCatalog message,
            ITenantContext tenant)
            : base (db, validator, message, tenant)
        {
        }
        #endregion

        #region Methods
        
        /// <summary>
        /// Applies updates specific to Category
        /// </summary>
        /// <param name="category"></param>
        /// <param name="dto"></param>
        protected override void ApplyEntitySpecificUpdates(Category category, CategoryUpdateDTO dto)
        {
        }
        #endregion
    }
}
