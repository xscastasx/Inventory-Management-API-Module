using InventoryManagement.API.Data;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;
using Microsoft.EntityFrameworkCore;

public class AttributeDefinitionService : IAttributeDefinitionService
{
    private readonly AppDbContext _db;
    private readonly ServiceHelpers _helpers;

    public AttributeDefinitionService(AppDbContext db, ServiceHelpers helpers)
    {
        _db = db;
        _helpers = helpers;
    }

    // CREATE
    public async Task<AttributeDefinition?> CreateAsync(AttributeDefinitionCreateDTO dto)
    {
        if (!await _helpers.ProductTypeExistsAsync(dto.ProductTypeId))
            return null;

        if (await AttributeNameExistsAsync(dto.ProductTypeId, dto.Name))
            return null;

        var dataType = MapToEnum(dto.DataType);

        var def = new AttributeDefinition //This should go into a mapper
        {
            Name = dto.Name,
            DataType = dataType,
            IsRequired = dto.IsRequired,
            ProductTypeId = dto.ProductTypeId,
        };

        _db.AttributeDefinitions.Add(def);
        await _db.SaveChangesAsync();

        return def;
    }

    // READ BY ID
    public async Task<AttributeDefinition?> GetByIdAsync(int id)
    {
        return await _db.AttributeDefinitions
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    // LIST ALL FOR A PRODUCT TYPE
    public async Task<List<AttributeDefinition>> GetByProductTypeAsync(int productTypeId)
    {
        return await _db.AttributeDefinitions
            .Where(d => d.ProductTypeId == productTypeId)
            .ToListAsync();
    }

    // UPDATE
    public async Task<AttributeDefinition?> UpdateAsync(int id, AttributeDefinitionUpdateDTO dto)
    {
        var def = await _db.AttributeDefinitions.FindAsync(id);

        if (def == null)
            return null;

        if (dto.Name != null)
            def.Name = dto.Name;

        if (dto.DataType != null)
            def.DataType = MapToEnum(dto.DataType);

        def.IsRequired = dto.IsRequired ?? def.IsRequired;

        await _db.SaveChangesAsync();

        return def;
    }

    // DELETE
    public async Task<bool> DeleteAsync(int id)
    {
        var def = await _db.AttributeDefinitions.FindAsync(id);

        if (def == null)
            return false;

        _db.AttributeDefinitions.Remove(def);
        await _db.SaveChangesAsync();

        return true;
    }

    private async Task<bool> AttributeNameExistsAsync(int productTypeId, string name)
    {
        return await _db.AttributeDefinitions.AnyAsync(d => d.ProductTypeId == productTypeId && d.Name == name);
    }

    private AttributeDataType MapToEnum(string type)
    {
        return type.Trim().ToLower() switch
        {
            "text" => AttributeDataType.Text,
            "number" => AttributeDataType.Number,
            "decimal" => AttributeDataType.Decimal,
            "yesno" => AttributeDataType.Boolean,
            "boolean" => AttributeDataType.Boolean,
            "date" => AttributeDataType.Date,
            "dropdown" => AttributeDataType.Dropdown,
            _ => throw new ArgumentException($"Invalid attribute data type: {type}")
        };
    }
}
