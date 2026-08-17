using FluentValidation;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.Auth;

namespace InventoryManagement.API.Updaters
{
    public abstract class EntityUpdater<TEntity, TUpdateDTO>
        : BaseUpdater<TEntity, TUpdateDTO>
        where TEntity : class, IEntityWithName, ITenantOwned
    {
        protected EntityUpdater(AppDbContext db, IValidator<TUpdateDTO> validator, IMessageCatalog messageCatalog,
            ITenantContext tenant)
            : base(db, validator, messageCatalog, tenant)
        {
        }

        protected override void ApplyEntitySpecificUpdates(TEntity entity, TUpdateDTO dto)
        {
            // Default behavior: do nothing.
            // Derived classes override this to add entity-specific rules.
        }
    }
}
