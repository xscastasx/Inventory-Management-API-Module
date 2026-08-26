using FluentValidation.Results;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.Auth;
using InventoryManagement.API.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Base Service, mostly for normalized responses, db calls and queries
/// </summary>
public abstract class BaseService 
{
    #region Fields
    protected readonly AppDbContext _db;
    protected readonly IMessageCatalog _message;
    protected readonly ServiceHelpers _helper;
    protected readonly ITenantContext _tenant;
    #endregion

    #region Constructor
    protected BaseService(AppDbContext db, IMessageCatalog message, ServiceHelpers helper, ITenantContext tenant)
    {
        _db = db;
        _message = message;
        _helper = helper;
        _tenant = tenant;
    }
    #endregion

    #region Methods
    /// <summary>
    /// Method for normalizing a NotFound.T response
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="entityName"></param>
    /// <returns>A Result.T.Failure object</returns>
    protected Result<T> NotFound<T>(string entityName)
    {
        var error = Error.NotFound(
            $"{entityName}.NotFound",
            _message.NotFound(entityName)
        );

        return Result<T>.Failure(new List<Error> { error });
    }

    /// <summary>
    /// Method for normalizing a Conflit.T response
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="code"></param>
    /// <param name="message"></param>
    /// <returns>Result.T.Failure object</returns>
    protected Result<T> Conflict<T>(string entityName, string code, string message)
    {
        var error = Error.Conflict(
            $"{entityName}.{code}",
            message
            );
        return Result<T>.Failure(new List<Error> { error });
    }

    /// <summary>
    /// Method for normalizing a BusinessRule.T response
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="code"></param>
    /// <param name="message"></param>
    /// <returns>Result.T.Failure object</returns>
    protected Result<T> BusinessRule<T>(string entityName, string code, string message)
    {
        var error = Error.BusinessRule(
            $"{entityName}.{code}",
            message
        );
        return Result<T>.Failure(new List<Error> { error });
    }

    /// <summary>
    /// Method for normalizaing Tenant Mismatch responses
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="entityName"></param>
    /// <returns></returns>
    protected Result<T> TenantMismatch<T>(string entityName)
    {
        var error = Error.Unauthorized(
            $"{entityName}.TenantMismatch",
            _message.TenantMismatchConflict(entityName)
        );

        return Result<T>.Failure(new List<Error> { error });
    }

    /// <summary>
    /// Saves into the database
    /// </summary>
    /// <returns></returns>
    protected async Task SaveAsync()
    {
        await _db.SaveChangesAsync();
    }
    /// <summary>
    /// Method for wrapping an Entity to an IQueryable
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <returns>TEntity as IQueryable</returns>
    protected IQueryable<TEntity> Query<TEntity>() 
        where TEntity : class, ITenantOwned
    {
        return _db.Set<TEntity>()
        .Where(e => e.ClientId == _tenant.ClientId);
    }

    /// <summary>
    /// Method for getting an entity by id
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="id"></param>
    /// <returns>Result.T</returns>
    protected async Task<Result<TEntity>> FindOrNotFoundAsync<TEntity>(int id)
        where TEntity : class, ITenantOwned, IHasId
    {
        var entity = await _db.Set<TEntity>()
        .Where(e => e.ClientId == _tenant.ClientId)
        .FirstOrDefaultAsync(e => e.Id == id);

        if (entity == null)
            return NotFound<TEntity>(typeof(TEntity).Name);

        return Result<TEntity>.Success(entity);
    }

    /// <summary>
    /// Method for adding the TEntity to the db (not for saving)
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="entity"></param>
    /// <returns></returns>
    protected async Task AddAsync<TEntity>(TEntity entity)
        where TEntity : class
    {
        if (entity is ITenantOwned owned)
            owned.ClientId = _tenant.ClientId;

        await _db.Set<TEntity>().AddAsync(entity);
    }

    /// <summary>
    /// Method that check if an entity exist with the given ID
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="id"></param>
    /// <returns></returns>
    protected async Task<bool> ExistsAsync<TEntity>(int id)
        where TEntity : class, ITenantOwned, IHasId
    {
        return await _db.Set<TEntity>()
        .AnyAsync(e => e.Id == id && e.ClientId == _tenant.ClientId);
    }
    #endregion
}
