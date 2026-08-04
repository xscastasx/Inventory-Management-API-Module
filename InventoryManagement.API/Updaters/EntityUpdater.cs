using FluentValidation;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;

namespace InventoryManagement.API.Updaters
{
    public abstract class EntityUpdater<TEntity, TUpdateDTO>
        : BaseUpdater<TEntity, TUpdateDTO>
        where TEntity : class, IEntityWithName
    {
        protected EntityUpdater(AppDbContext db, IValidator<TUpdateDTO> validator, IMessageCatalog messageCatalog)
            : base(db, validator, messageCatalog)
        {
        }

        protected override void ApplyEntitySpecificUpdates(TEntity entity, TUpdateDTO dto)
        {
            // Default behavior: do nothing.
            // Derived classes override this to add entity-specific rules.
        }
    }
}
