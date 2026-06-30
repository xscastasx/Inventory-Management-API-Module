using InventoryManagement.API.Data;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.AttributeDefinitions;
using InventoryManagement.API.Mappers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;
using Microsoft.EntityFrameworkCore;

public class AttributeDefinitionService : IAttributeDefinitionService
{
    private readonly AppDbContext _db;
    private readonly ServiceHelpers _helpers;
    private readonly IAttributeDefinitionFactory _factory;
    private readonly IAttributeDefinitionRules _rules;
    private readonly IAttributeDefinitionUpdater _updater;
    private readonly IMessageCatalog _message;

    public AttributeDefinitionService(AppDbContext db, ServiceHelpers helpers, 
        IAttributeDefinitionFactory factory, IAttributeDefinitionRules rules, IAttributeDefinitionUpdater updater, 
        IMessageCatalog messageCatalog)
    {
        _db = db;
        _helpers = helpers;
        _factory = factory;
        _rules = rules;
        _updater = updater;
        _message = messageCatalog;
    }

    public async Task<ApiResponse<AttributeDefinitionReadDTO?>> CreateAsync(AttributeDefinitionCreateDTO dto)
    {

        if (!await _helpers.ProductTypeExistsAsync(dto.ProductTypeId)) //Prevents creation for a ProductType that does not exist
            return ApiResponse<AttributeDefinitionReadDTO?>.Fail(_message.EntityNotExists("product type"));

        if (await _rules.AttributeNameExistsAsync(dto.ProductTypeId, dto.Name)) //Handles duplicate names
            return ApiResponse<AttributeDefinitionReadDTO?>.Fail(_message.EntityNameExists("Attribute definition"));

        var def = _factory.Create(dto);

        _db.AttributeDefinitions.Add(def);
        await _db.SaveChangesAsync();

        var dtoRead = AttributeDefinitionMapper.ToReadDTO(def);

        return ApiResponse<AttributeDefinitionReadDTO?>.Ok(dtoRead);
    }

    public async Task<ApiResponse<AttributeDefinitionReadDTO?>> GetByIdAsync(int id)
    {
        var def = await _db.AttributeDefinitions.FindAsync(id);

        if (def == null)
            return ApiResponse<AttributeDefinitionReadDTO?>.Fail(_message.NotFound("Attribute definition"));

        var dtoRead = AttributeDefinitionMapper.ToReadDTO(def);

        return ApiResponse<AttributeDefinitionReadDTO?>.Ok(dtoRead);
    }

    public async Task<ApiResponse<List<AttributeDefinitionReadDTO>>> GetByProductTypeAsync(int productTypeId)
    {
        var results = await _db.AttributeDefinitions
            .Where(d => d.ProductTypeId == productTypeId)
            .ToListAsync();

        if (results.Count == 0) //For when a ProductType doesn't contain that AttributeDefinition
                return ApiResponse<List<AttributeDefinitionReadDTO>>
                .Fail(_message.NoEntityWithEntity("product types", "attribute definition"));

        var dtoRead = results.Select(AttributeDefinitionMapper.ToReadDTO).ToList();

        return ApiResponse<List<AttributeDefinitionReadDTO>>.Ok(dtoRead);
    }

    public async Task<ApiResponse<AttributeDefinitionReadDTO?>> UpdateAsync(int id, AttributeDefinitionUpdateDTO dto)
    {
        var result = await _db.AttributeDefinitions.FindAsync(id);

        if (result == null)
            return ApiResponse<AttributeDefinitionReadDTO?>.Fail(_message.NotFound("Attribute definition"));

        //If a Definition other than the one being edited has the same name then this is TRUE
        if (dto.Name != null &&
            await _rules.AttributeNameExistsAsync(result.ProductTypeId, dto.Name, result.Id)) 
                 return ApiResponse<AttributeDefinitionReadDTO?>
                .Fail(_message.EntityWithEntityName("Attribute definition", "product type")); 
        

        if (result.IsSystem && dto.DataType != null) //Prevents System-Defined attribute changes
            return ApiResponse<AttributeDefinitionReadDTO?>.Fail(_message.SystemCannotChange("attribute definition"));

        _updater.ApplyUpdates(result, dto);

        await _db.SaveChangesAsync();

        var dtoRead = AttributeDefinitionMapper.ToReadDTO(result);

        return ApiResponse<AttributeDefinitionReadDTO?>.Ok(dtoRead);
    }


    // DELETE
    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var result = await _db.AttributeDefinitions.FindAsync(id);

        if (result == null)
            return ApiResponse<bool>.Fail(_message.NotFound("attribute definition"));

        var rule = await _rules.CanDeleteAsync(id);

        switch (rule)
        {
            case DeleteDefinitionResult.IsSystem:
                return ApiResponse<bool>.Fail(_message.SystemCannotDelete("attribute definition"));

            case DeleteDefinitionResult.HasAssignedValues:
                return ApiResponse<bool>.Fail(_message.HasAssignedValues("attribute definition"));

            case DeleteDefinitionResult.CanDelete:
                _db.AttributeDefinitions.Remove(result);
                await _db.SaveChangesAsync();
                return ApiResponse<bool>.Ok(true);
        }

        return ApiResponse<bool>.Fail("Unknown delete rule failure.");
    }
}
