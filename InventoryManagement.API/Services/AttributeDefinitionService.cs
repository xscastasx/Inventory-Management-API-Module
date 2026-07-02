using InventoryManagement.API.Data;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.AttributeDefinitions;
using InventoryManagement.API.Mappers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices.Marshalling;

public class AttributeDefinitionService : IAttributeDefinitionService
{
    private readonly AppDbContext _db;
    private readonly ServiceHelpers _helpers;
    private readonly IAttributeDefinitionFactory _factory;
    private readonly IAttributeDefinitionRules _rules;
    private readonly IAttributeDefinitionUpdater _updater;
    private readonly IMessageCatalog _message;
    private readonly AttributeDefinitionCreateDTOValidator _validator;

    public AttributeDefinitionService(AppDbContext db, ServiceHelpers helpers, 
        IAttributeDefinitionFactory factory, IAttributeDefinitionRules rules, IAttributeDefinitionUpdater updater, 
        IMessageCatalog messageCatalog, AttributeDefinitionCreateDTOValidator validator)
    {
        _db = db;
        _helpers = helpers;
        _factory = factory;
        _rules = rules;
        _updater = updater;
        _message = messageCatalog;
        _validator = validator;
    }

    public async Task<Result<AttributeDefinitionReadDTO?>> CreateAsync(AttributeDefinitionCreateDTO dto)
    {

        var validation = await _validator.ValidateAsync(dto);

        if (!validation.IsValid)
        {
            var errors = validation.Errors.Select(f => Error.Validation(f.ErrorCode, f.ErrorMessage))
            .ToList();
            return Result<AttributeDefinitionReadDTO?>.Failure(errors);
        }
        var def = _factory.Create(dto);

        _db.AttributeDefinitions.Add(def);
        await _db.SaveChangesAsync();

        var dtoRead = AttributeDefinitionMapper.ToReadDTO(def);

        return Result<AttributeDefinitionReadDTO?>.Success(dtoRead);
    }

    public async Task<Result<AttributeDefinitionReadDTO?>> GetByIdAsync(int id)
    {
        var results = await _db.AttributeDefinitions
    .Include(d => d.ProductType)
    .FirstOrDefaultAsync(d => d.Id == id);

        if (results == null)
        {
            var error = Error.NotFound("AttributeDefinition.NotFound", _message.NotFound("Attribute definition"));
            return Result<AttributeDefinitionReadDTO?>.Failure(new List<Error> { error });
        }
        var dtoRead = AttributeDefinitionMapper.ToReadDTO(results);

        return Result<AttributeDefinitionReadDTO?>.Success(dtoRead);
    }

    public async Task<Result<List<AttributeDefinitionReadDTO>>> GetByProductTypeAsync(int productTypeId)
    {
        var results = await _db.AttributeDefinitions
            .Where(d => d.ProductTypeId == productTypeId).Include(d => d.ProductType)
            .ToListAsync();

        if (results.Count == 0) //For when a ProductType doesn't contain that AttributeDefinition
        {
            var error = Error.BusinessRule("ProductType.HasNo.AttributeDefinition", 
                _message.NoEntityWithEntity("product types", "attribute definition"));
            return Result<List<AttributeDefinitionReadDTO>>
            .Failure(new List<Error> { error});
        }

        var dtoRead = results.Select(AttributeDefinitionMapper.ToReadDTO).ToList();

        return Result<List<AttributeDefinitionReadDTO>>.Success(dtoRead);
    }

    public async Task<Result<AttributeDefinitionReadDTO?>> UpdateAsync(int id, AttributeDefinitionUpdateDTO dto)
    {
        var entity = await _db.AttributeDefinitions.Include(d => d.ProductType).FirstOrDefaultAsync(d => d.Id == id) ;

        if (entity == null)
        {
            var error = Error.NotFound("AttributeDefinition.NotFound", _message.NotFound("Attribute definition"));
            return Result<AttributeDefinitionReadDTO?>.Failure(new List<Error> { error });
        }

        var updateResult = await _updater.ApplyUpdatesAsync(entity, dto);
        if (!updateResult.IsSuccess)
            return Result<AttributeDefinitionReadDTO?>.Failure(updateResult.Errors);

        await _db.SaveChangesAsync();

        var dtoRead = AttributeDefinitionMapper.ToReadDTO(entity);

        return Result<AttributeDefinitionReadDTO?>.Success(dtoRead);
    }


    // DELETE
    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var entity = await _db.AttributeDefinitions.FindAsync(id);

        if (entity == null)
        {
            var error = Error.NotFound("AttributeDefinition.NotFound", _message.NotFound("Attribute definition"));
            return Result<bool>.Failure(new List<Error> { error });
        }
        var rule = await _rules.CanDeleteAsync(id);

        switch (rule)
        {
            case DeleteDefinitionResult.IsSystem:
                var error = Error.BusinessRule("AttributeDefinition.IsSystem", _message.SystemCannotDelete("attribute definition"));
                return Result<bool>.Failure(new List<Error> { error });

            case DeleteDefinitionResult.HasAssignedValues:
                error = Error.BusinessRule("AttributeDefinition.HasValues",
                    _message.HasAssignedValues("Attribute definition", "attribute values"));
                return Result<bool>.Failure(new List<Error> { error });

            case DeleteDefinitionResult.CanDelete:
                _db.AttributeDefinitions.Remove(entity);
                await _db.SaveChangesAsync();
                return Result<bool>.Success(true);
        }

        var unknownError = Error.Conflict("Unknown.Error", "An unknown error ocurred."); //This should never trigger
        return Result<bool>.Failure(new List<Error> { unknownError });
    }
}
