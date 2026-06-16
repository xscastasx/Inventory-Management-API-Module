using InventoryManagement.API.Data;
using InventoryManagement.API.Domain;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.DTOs.ProductType;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Services
{
    public class AttributeDefinitionService
    {
        private readonly AppDbContext _db;
        private readonly ServiceHelpers _helpers;

        public AttributeDefinitionService(AppDbContext db, ServiceHelpers helpers)
        {
            _db = db;
            _helpers = helpers;
        }

        public async Task<ProductAttributeDefinition?> CreateAsync(AttributeDefinitionCreateDTO dto) //DTO to Entity
        {
            if (!await _helpers.ProductTypeExistsAsync(dto.ProductTypeId))
                return null; //Here

            if (await AttributeNameExistsAsync(dto.ProductTypeId, dto.Name))
                return null; //Here

            var internalType = MapToInternalType(dto.DataType);

            var def = new ProductAttributeDefinition
            {
                Name = dto.Name,
                DataType = internalType,
                IsRequired = dto.IsRequired,
                ProductTypeId = dto.ProductTypeId
            };

            _db.ProductAttributeDefinitions.Add(def);
            await _db.SaveChangesAsync();

            return def;
        }

        private string MapToInternalType(string userType)
        {
            return userType.ToLower() switch
            {
                "text" => "string",
                "number" => "number",
                "yesno" => "boolean",
                "date" => "date",
                "decimal" => "decimal",
                _ => throw new Exception("Invalid attribute type")
            };
        }

        private async Task<bool> AttributeNameExistsAsync(int id, string name)
        {
            return await _db.ProductAttributeDefinitions.AnyAsync(d => d.ProductTypeId == id && d.Name == name);
        }

        //We probably need to add Read, Update and Delete

    }
}
