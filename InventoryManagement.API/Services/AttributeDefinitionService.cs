using InventoryManagement.API.Data;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Mappers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

public class AttributeDefinitionService : IAttributeDefinitionService
{
    private readonly AppDbContext _db;
    private readonly ServiceHelpers _helpers;
    private readonly IAttributeDefinitionFactory _factory;
    private readonly IAttributeDefinitionRules _rules;
    private readonly IAttributeDefinitionUpdater _updater;

    public AttributeDefinitionService(AppDbContext db, ServiceHelpers helpers, 
        IAttributeDefinitionFactory factory, IAttributeDefinitionRules rules, IAttributeDefinitionUpdater updater)
    {
        _db = db;
        _helpers = helpers;
        _factory = factory;
        _rules = rules;
        _updater = updater;
    }

    // CREATE
    public async Task<ApiResponse<AttributeDefinitionReadDTO?>> CreateAsync(AttributeDefinitionCreateDTO dto)
    {
        Console.WriteLine($"Creating AttributeDefinition for ProductTypeId = {dto.ProductTypeId}");

        if (!await _helpers.ProductTypeExistsAsync(dto.ProductTypeId))
            return ApiResponse<AttributeDefinitionReadDTO>.Fail("No product type exists.");

        if (await AttributeNameExistsAsync(dto.ProductTypeId, dto.Name))
            return ApiResponse<AttributeDefinitionReadDTO>.Fail("An attribute with that name already exists.");

        var def = _factory.Create(dto);

        _db.AttributeDefinitions.Add(def);
        await _db.SaveChangesAsync();

        var dtoRead = AttributeDefinitionMapper.ToReadDTO(def);

        return ApiResponse<AttributeDefinitionReadDTO>.Ok(dtoRead);
    }

    // READ BY ID
    public async Task<ApiResponse<AttributeDefinitionReadDTO?>> GetByIdAsync(int id)
    {
        var result = await _db.AttributeDefinitions
            .FirstOrDefaultAsync(d => d.Id == id);

        if (result == null)
            return ApiResponse<AttributeDefinitionReadDTO>.Fail("No definition found");

        var dtoRead = AttributeDefinitionMapper.ToReadDTO(result);

        return ApiResponse<AttributeDefinitionReadDTO>.Ok(dtoRead);
    }

    // LIST ALL FOR A PRODUCT TYPE
    public async Task<ApiResponse<List<AttributeDefinitionReadDTO>>> GetByProductTypeAsync(int productTypeId)
    {
        var results = await _db.AttributeDefinitions
            .Where(d => d.ProductTypeId == productTypeId)
            .ToListAsync();

        if (results.Count == 0)
                return ApiResponse<List<AttributeDefinitionReadDTO>>.Fail("No product types with that definition found.");

        var dtoRead = results.Select(AttributeDefinitionMapper.ToReadDTO).ToList();

        return ApiResponse<List<AttributeDefinitionReadDTO>>.Ok(dtoRead);
    }

    // UPDATE
    public async Task<ApiResponse<AttributeDefinitionReadDTO?>> UpdateAsync(int id, AttributeDefinitionUpdateDTO dto)
    {
        var def = await _db.AttributeDefinitions.FindAsync(id);

        if (def == null)
            return ApiResponse<AttributeDefinitionReadDTO?>.Fail("Definition not found");

        // RULE: Name uniqueness
        if (dto.Name != null &&
            await _rules.NameExistsAsync(dto.Name, def.ProductTypeId, id))
        {
            return ApiResponse<AttributeDefinitionReadDTO?>.Fail("Name already exists for this ProductType.");
        }

        // RULE: System attributes cannot change DataType
        if (def.IsSystem && dto.DataType != null)
            return ApiResponse<AttributeDefinitionReadDTO?>.Fail("System attributes cannot change data type.");

        // APPLY UPDATES
        _updater.ApplyUpdates(def, dto);

        await _db.SaveChangesAsync();

        var dtoRead = AttributeDefinitionMapper.ToReadDTO(def);

        return ApiResponse<AttributeDefinitionReadDTO>.Ok(dtoRead);
    }


    // DELETE
    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var def = await _db.AttributeDefinitions.FindAsync(id);

        if (def == null)
            return ApiResponse<bool>.Fail("AttributeDefinition not found.");

        // RULE: System attributes cannot be deleted
        if (def.IsSystem)
            return ApiResponse<bool>.Fail("System attributes cannot be deleted.");

        // RULE: Cannot delete if any product has a value for this definition
        if (await _rules.HasAssignedValuesAsync(id))
            return ApiResponse<bool>.Fail("Cannot delete this attribute because products have values assigned to it.");

        _db.AttributeDefinitions.Remove(def);
        await _db.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true);
    }


    private async Task<bool> AttributeNameExistsAsync(int productTypeId, string name)
    {
        return await _db.AttributeDefinitions.AnyAsync(d => d.ProductTypeId == productTypeId && d.Name == name);
    }
}
