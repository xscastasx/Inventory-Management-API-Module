using FluentValidation;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.Auth;
using InventoryManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Updaters
{
    /// <summary>
    /// A Base Updater from where all other updaters inherit
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TUpdateDTO"></typeparam>
    public abstract class BaseUpdater<TEntity, TUpdateDTO>
    where TEntity : class, IEntityWithName, ITenantOwned
    {
        #region Fields
        protected readonly ITenantContext _tenant;
        protected readonly AppDbContext _db;
        protected readonly IValidator<TUpdateDTO> _validator;
        protected readonly IMessageCatalog _message;
        #endregion

        #region Constructor
        protected BaseUpdater(
            AppDbContext db,
            IValidator<TUpdateDTO> validator,
            IMessageCatalog messageCatalog,
            ITenantContext tenant)
        {
            _db = db;
            _validator = validator;
            _message = messageCatalog;
            _tenant = tenant;
        }
        #endregion

        #region Methods

        /// <summary>
        /// Method for applying updates
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="dto"></param>
        /// <returns>Result.TEntity</returns>
        public async Task<Result<TEntity>> ApplyUpdatesAsync(TEntity entity, TUpdateDTO dto)
        {
            // 0. Tenant ownership check
            if (entity.ClientId != _tenant.ClientId)
            {
                var error = Error.Unauthorized(
                    "Tenant.Mismatch",
                    _message.TenantMismatch()
                );

                return Result<TEntity>.Failure(new List<Error> { error });
            }

            // 1. Validate DTO
            var validation = await _validator.ValidateAsync(dto);
            if (!validation.IsValid)
            {
                var errors = validation.Errors
                    .Select(e => Error.Validation(e.ErrorCode, e.ErrorMessage))
                    .ToList();

                return Result<TEntity>.Failure(errors);
            }

            // 2. Tenant-scoped name uniqueness
            if (dto is IHasNameUpdate nameDto && nameDto.Name is not null)
            {
                bool exists = await _db.Set<TEntity>()
                    .Where(x => x.ClientId == _tenant.ClientId)
                    .AnyAsync(x => x.Name == nameDto.Name && x.Id != entity.Id);

                if (exists)
                {
                    var error = Error.Conflict(
                        "Entity.Name.Exists",
                        _message.EntityNameExists($"{entity}")
                    );

                    return Result<TEntity>.Failure(new List<Error> { error });
                }
            }

            // 3. Shared updates
            ApplySharedUpdates(entity, dto);

            // 4. Entity-specific updates
            ApplyEntitySpecificUpdates(entity, dto);

            return Result<TEntity>.Success(entity);
        }

        /// <summary>
        /// Checks if the dto implements the IHasNameUpdate Interface and applies the name update
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="dto"></param>
        protected virtual void ApplySharedUpdates(TEntity entity, TUpdateDTO dto)
        {
            if (dto is IHasNameUpdate nameDto && nameDto.Name is not null)
            {
                entity.Name = nameDto.Name;
            }
        }

        /// <summary>
        /// Overridable method that applies updates specific to each entity
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="dto"></param>
        protected abstract void ApplyEntitySpecificUpdates(TEntity entity, TUpdateDTO dto);
        #endregion
    }
}
