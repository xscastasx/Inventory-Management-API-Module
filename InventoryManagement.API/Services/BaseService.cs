using FluentValidation.Results;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.Domain;
using Microsoft.EntityFrameworkCore;

public abstract class BaseService
{
    protected readonly AppDbContext _db;
    protected readonly IMessageCatalog _message;

    protected BaseService(AppDbContext db, IMessageCatalog message)
    {
        _db = db;
        _message = message;
    }

    // -----------------------------
    // Result Helpers
    // -----------------------------

    protected Result<T> NotFound<T>(string entityName)
    {
        var error = Error.NotFound(
            $"{entityName}.NotFound",
            _message.NotFound(entityName)
        );

        return Result<T>.Failure(new List<Error> { error });
    }

    protected Result<T> Conflict<T>(string code, string message)
    {
        var error = Error.Conflict(code, message);
        return Result<T>.Failure(new List<Error> { error });
    }
    protected Result<T> BusinessRule<T>(string code, string message)
    {
        var error = Error.BusinessRule(code, message);
        return Result<T>.Failure(new List<Error> { error });
    }
    protected Result<T> ValidationFailure<T>(IEnumerable<Error> errors)
    {
        return Result<T>.Failure(errors.ToList());
    }

    protected Result<T> ValidationFailureFromFluent<T>(FluentValidation.Results.ValidationResult validation)
    {
        return ValidationFailure<T>(ToDomainErrors(validation.Errors));
    }


    protected IEnumerable<Error> ToDomainErrors(IEnumerable<ValidationFailure> failures)
    {
        return failures.Select(f =>
            Error.Validation(
                f.ErrorCode ?? "Validation.Error",
                f.ErrorMessage
            )
        );
    }


    // -----------------------------
    // EF Core Helpers
    // -----------------------------

    protected async Task SaveAsync()
    {
        await _db.SaveChangesAsync();
    }
    protected IQueryable<TEntity> Query<TEntity>() where TEntity : class
    {
        return _db.Set<TEntity>().AsQueryable();
    }


    protected async Task<Result<TEntity>> FindOrNotFoundAsync<TEntity>(int id)
        where TEntity : class
    {
        var entity = await _db.Set<TEntity>().FindAsync(id);

        if (entity == null)
            return NotFound<TEntity>(typeof(TEntity).Name);

        return Result<TEntity>.Success(entity);
    }

    protected async Task AddAsync<TEntity>(TEntity entity)
        where TEntity : class
    {
        await _db.Set<TEntity>().AddAsync(entity);
    }

    protected async Task<bool> ExistsAsync<TEntity>(int id)
        where TEntity : class, IHasId
    {
        return await _db.Set<TEntity>().AnyAsync(e => e.Id == id);
    }
}
