using FluentValidation;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.Auth;
using InventoryManagement.API.Interfaces.Categories;
using InventoryManagement.API.Models.DTOs.Categories;


namespace InventoryManagement.API.Updaters
{
    public class CategoryUpdater : EntityUpdater<Category, CategoryUpdateDTO>, ICategoryUpdater
    {
        public CategoryUpdater(AppDbContext db, IValidator<CategoryUpdateDTO> validator, IMessageCatalog message,
            ITenantContext tenant)
            : base (db, validator, message, tenant)
        {
        }

        protected override void ApplyEntitySpecificUpdates(Category entity, CategoryUpdateDTO dto)
        {
            // Nothing yet — Category only has Name for now.
            // BaseUpdater already handles Name updates.
        }
    }
}
