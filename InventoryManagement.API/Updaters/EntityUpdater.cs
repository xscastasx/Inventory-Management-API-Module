using FluentValidation;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.Auth;

namespace InventoryManagement.API.Updaters
{
    /// <summary>
    /// Updater for Entities, inherits from Base Updater
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TUpdateDTO"></typeparam>
    public abstract class EntityUpdater<TEntity, TUpdateDTO>
        : BaseUpdater<TEntity, TUpdateDTO>
        where TEntity : class, IEntityWithName, ITenantOwned
    {
        #region Constructor
        protected EntityUpdater(AppDbContext db, IValidator<TUpdateDTO> validator, IMessageCatalog messageCatalog,
            ITenantContext tenant)
            : base(db, validator, messageCatalog, tenant)
        {
        }
        #endregion

        #region Methods
        /// <summary>
        /// Derived classes override this to add entity-specific rules.
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="dto"></param>
        protected override void ApplyEntitySpecificUpdates(TEntity entity, TUpdateDTO dto)
        {  
        }
        #endregion
    }
}
