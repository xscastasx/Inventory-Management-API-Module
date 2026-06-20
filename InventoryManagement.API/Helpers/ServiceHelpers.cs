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

        public async Task<ValidationResult> ValidateProductForCreationAsync(ProductCreateDTO dto)
        {
            var result = new ValidationResult();

            var categoryExists = await CategoryExistsAsync(dto.CategoryId);
            var typeExists = await ProductTypeExistsAsync(dto.ProductTypeId);
            var defsExist = await ProductTypeHasDefinitionsAsync(dto.ProductTypeId);

            if (!categoryExists)
                result.Errors.Add("Category does not exist.");

            if (!typeExists)
                result.Errors.Add("ProductType does not exist.");

            if (!defsExist)
                result.Errors.Add("ProductType has no AttributeDefinitions.");

            result.IsValid = result.Errors.Count == 0;
            return result;

        }
    }
}
