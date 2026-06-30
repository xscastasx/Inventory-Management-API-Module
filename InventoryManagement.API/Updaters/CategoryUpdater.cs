using FluentValidation;
using InventoryManagement.API.Data;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.Categories;
using InventoryManagement.API.Models.DTOs.Categories;
using InventoryManagement.API.Validators;

namespace InventoryManagement.API.Updaters
{
    public class CategoryUpdater : EntityUpdater<Category, CategoryUpdateDTO>, ICategoryUpdater
    {
        public CategoryUpdater(AppDbContext db, IValidator<CategoryUpdateDTO> validator, IMessageCatalog message)
            : base (db, validator, message)
        {
        }

        protected override void ApplyEntitySpecificUpdates(Category entity, CategoryUpdateDTO dto)
        {
            // Nothing yet — Category only has Name for now.
            // BaseUpdater already handles Name updates.
        }
    }
}
