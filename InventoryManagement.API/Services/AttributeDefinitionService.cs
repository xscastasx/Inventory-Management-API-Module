using InventoryManagement.API.Configuration;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.AttributeDefinitions;
using InventoryManagement.API.Mappers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Service for the Attribute Definitions
/// </summary>
public class AttributeDefinitionService : BaseService, IAttributeDefinitionService
{
    #region Fields
    private readonly IAttributeDefinitionFactory _factory;
    private readonly IAttributeDefinitionRules _rules;
    private readonly IAttributeDefinitionUpdater _updater;
    private readonly AttributeDefinitionCreateDTOValidator _validator;
    private readonly AttributeSynchronizer _sync;
    private readonly ServiceHelpers _helper;
    #endregion

    #region Constructor
    public AttributeDefinitionService(AppDbContext db,
        IAttributeDefinitionFactory factory, IAttributeDefinitionRules rules, IAttributeDefinitionUpdater updater,
        IMessageCatalog messageCatalog, AttributeDefinitionCreateDTOValidator validator, AttributeSynchronizer sync,
        ServiceHelpers helper)
        : base(db, messageCatalog, helper)
    {
        _factory = factory;
        _rules = rules;
        _updater = updater;
        _validator = validator;
        _sync = sync;
        _helper = helper;
    }
    #endregion

    #region Methods

    /// <summary>
    /// Method for Creating an Attribute Definition
    /// </summary>
    /// <param name="dto"></param>
    /// <returns>A Result.AttributeDefinitionReadDTO</returns>
    public async Task<Result<AttributeDefinitionReadDTO?>> CreateAsync(AttributeDefinitionCreateDTO dto)
    {
        //FluentValidation validator
        var validation = await _validator.ValidateAsync(dto);

        if (!validation.IsValid)
            return _helper.ValidationFailureFromFluent<AttributeDefinitionReadDTO?>(validation);

        var def = _factory.Create(dto);

        await AddAsync(def);
        await SaveAsync();

        await _sync.SyncProductTypeAsync(def.ProductTypeId);

        var dtoRead = AttributeDefinitionMapper.ToReadDTO(def);

        return Result<AttributeDefinitionReadDTO?>.Success(dtoRead);
    }

    /// <summary>
    /// Method that gets All the Attribute Definitions
    /// </summary>
    /// <returns>A Result.List.AttributeDefinitionReadDTO</returns>
    public async Task<Result<List<AttributeDefinitionReadDTO?>>> GetAllAsync()
    {
       var results = await Query<AttributeDefinition>().Include(d => d.ProductType).ToListAsync();

        var dtoList = results.Select(AttributeDefinitionMapper.ToReadDTO).ToList();

        return Result<List<AttributeDefinitionReadDTO?>>.Success(dtoList);
    }

    /// <summary>
    /// Method for getting an Attribute Definition by it's ID
    /// </summary>
    /// <param name="id"></param>
    /// <returns>A Result.AttributeDefinitionReadDTO</returns>
    public async Task<Result<AttributeDefinitionReadDTO?>> GetByIdAsync(int id)
    {
        var results = await Query<AttributeDefinition>()
    .Include(d => d.ProductType)
    .FirstOrDefaultAsync(d => d.Id == id);

        if (results == null)
            return NotFound<AttributeDefinitionReadDTO?>("Attribute definition");

        var dtoRead = AttributeDefinitionMapper.ToReadDTO(results);

        return Result<AttributeDefinitionReadDTO?>.Success(dtoRead);
    }

    /// <summary>
    /// Method for getting all the Attribute Definitions for a Product Type
    /// </summary>
    /// <param name="productTypeId"></param>
    /// <returns>a Result.List.AttributeDefinitionReadDTO</returns>
    public async Task<Result<List<AttributeDefinitionReadDTO>>> GetByProductTypeAsync(int productTypeId)
    {
        var results = await Query<AttributeDefinition>()
            .Where(d => d.ProductTypeId == productTypeId).Include(d => d.ProductType)
            .ToListAsync();

        if (results.Count == 0) //For when a ProductType doesn't contain that AttributeDefinition
            return BusinessRule<List<AttributeDefinitionReadDTO>>(
            "ProductType", "HasNo.AttributeDefinition",
            _message.NoEntityWithEntity("product types", "attribute definition"));

        var dtoRead = results.Select(AttributeDefinitionMapper.ToReadDTO).ToList();

        return Result<List<AttributeDefinitionReadDTO>>.Success(dtoRead);
    }

    /// <summary>
    /// Method for updating an Attribute Definition
    /// </summary>
    /// <param name="id"></param>
    /// <param name="dto"></param>
    /// <returns>A Result.AttributeDefinitionReadDTO</returns>
    public async Task<Result<AttributeDefinitionReadDTO?>> UpdateAsync(int id, AttributeDefinitionUpdateDTO dto)
    {
        var entity = await Query<AttributeDefinition>().Include(d => d.ProductType).FirstOrDefaultAsync(d => d.Id == id) ;

        if (entity == null)
            return NotFound<AttributeDefinitionReadDTO?>("Attribute definition");

        var updateResult = await _updater.ApplyUpdatesAsync(entity, dto);
        if (!updateResult.IsSuccess)
            return Result<AttributeDefinitionReadDTO?>.Failure(updateResult.Errors);

        await SaveAsync();

        var dtoRead = AttributeDefinitionMapper.ToReadDTO(entity);

        return Result<AttributeDefinitionReadDTO?>.Success(dtoRead);
    }

    /// <summary>
    /// Method for deleting an Attribute Definition
    /// </summary>
    /// <param name="id"></param>
    /// <returns>A Result.Bool</returns>
    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var entity = await FindOrNotFoundAsync<AttributeDefinition>(id);

        if (!entity.IsSuccess)
            return Result<bool>.Failure(entity.Errors);
        
        var rule = await _rules.CanDeleteAsync(id);

        switch (rule)
        {
            case DeleteDefinitionResult.IsSystem:
                return Conflict<bool>("AttributeDefinition", "IsSystem", 
                    _message.SystemCannotDelete("attribute definition"));

            case DeleteDefinitionResult.HasAssignedValues:
                return BusinessRule<bool>("AttributeDefinition", "HasValues", 
                    _message.HasAssignedValues("Attribute definition", "attribute values"));

            case DeleteDefinitionResult.CanDelete:
                _db.AttributeDefinitions.Remove(entity.Value);
                await SaveAsync();
                await _sync.SyncProductTypeAsync(entity.Value.ProductTypeId);
                return Result<bool>.Success(true);
        }

        //This should never trigger
        return Conflict<bool>("Unknown", "Error", "An unknown error ocurred.");
    #endregion
    }
}
