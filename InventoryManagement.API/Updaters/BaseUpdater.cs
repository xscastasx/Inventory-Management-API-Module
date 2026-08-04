using FluentValidation;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Updaters
{
    public abstract class BaseUpdater<TEntity, TUpdateDTO>
        where TEntity : class, IEntityWithName

    {
        protected readonly AppDbContext _db;
        protected readonly IValidator<TUpdateDTO> _validator;
        protected readonly IMessageCatalog _message;

        protected BaseUpdater(AppDbContext db, IValidator<TUpdateDTO> validator, IMessageCatalog messageCatalog)
        {
            _db = db;
            _validator = validator;
            _message = messageCatalog;
        }

        public async Task<Result<TEntity>> ApplyUpdatesAsync(TEntity entity, TUpdateDTO dto)
        {
            // 1. Validate DTO

            var validation = await _validator.ValidateAsync(dto);
            if (!validation.IsValid)
            {
                var errors = validation.Errors.Select(e => Error.Validation(e.ErrorCode, e.ErrorMessage)).ToList();

                return Result<TEntity>.Failure(errors);
            }

            // 2. Check shared business rules (e.g., name uniqueness)

            if (dto is IHasNameUpdate nameDto && nameDto.Name is not null)
            {
                bool exists = await _db.Set<TEntity>().AnyAsync(x => x.Name == nameDto.Name && x.Id != entity.Id);

                if (exists)
                {
                    var error = Error.Conflict("Entity.Name.Exists", _message.EntityNameExists($"{entity}"));
                    return Result<TEntity>.Failure(new List<Error> { error });
                }
            }
            // 3. Apply shared field updates (e.g., Name)
            ApplySharedUpdates(entity, dto);

            // 4. Call entity-specific update logic
            ApplyEntitySpecificUpdates(entity, dto);

            return Result<TEntity>.Success(entity);
        }

        protected virtual void ApplySharedUpdates(TEntity entity, TUpdateDTO dto)
        {
            if (dto is IHasNameUpdate nameDto && nameDto.Name is not null)
            {
                entity.Name = nameDto.Name;
            }
        }

        protected abstract void ApplyEntitySpecificUpdates(TEntity entity, TUpdateDTO dto);
    }
}
