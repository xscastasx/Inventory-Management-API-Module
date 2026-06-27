using InventoryManagement.API.Data;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Helpers
{
    public class ServiceHelpers
    {
        private readonly AppDbContext _db;

        public ServiceHelpers(AppDbContext db)
        {
            _db = db;
        }

        public async Task<bool> CategoryExistsAsync(int id)
        {
            return await _db.Categories.AnyAsync(c => c.Id == id);
        }

        public async Task<bool> ProductTypeExistsAsync(int id)
        {
            return await _db.ProductTypes.AnyAsync(t  => t.Id == id);
        }

        public async Task<bool> ProductTypeHasDefinitionsAsync(int id)
        {
            return await _db.ProductTypes
                .Where(pt => pt.Id == id)
                .AnyAsync(pt => pt.AttributeDefinitions.Any());
        }
        public async Task<bool> ProductNameExistsAsync(string name)
        {
            return await _db.Products.AnyAsync(p => p.Name == name);
        }

        public async Task<ValidationResult> ValidateProductForCreationAsync(ProductCreateDTO dto)
        {
            var result = new ValidationResult();

            var nameExists = await ProductNameExistsAsync(dto.Name);
            var typeExists = await ProductTypeExistsAsync(dto.ProductTypeId);
            var defsExist = await ProductTypeHasDefinitionsAsync(dto.ProductTypeId);

            if (nameExists)
                result.Errors.Add("A product with that name already exists.");

            if (!typeExists)
                result.Errors.Add("ProductType does not exist.");

            if (!defsExist)
                result.Errors.Add("ProductType has no AttributeDefinitions.");

            result.IsValid = result.Errors.Count == 0;
            return result;

        }

        public AttributeDataType MapToEnum(string type)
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
}
