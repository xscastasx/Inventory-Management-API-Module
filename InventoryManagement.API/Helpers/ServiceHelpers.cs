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

            var categoryTask = CategoryExistsAsync(dto.CategoryId);
            var typeTask = ProductTypeExistsAsync(dto.ProductTypeId);
            var defsTask = ProductTypeHasDefinitionsAsync(dto.ProductTypeId);

            await Task.WhenAll(categoryTask, typeTask, defsTask);

            if (!categoryTask.Result)
                result.Errors.Add("Category does not exist.");

            if (!typeTask.Result)
                result.Errors.Add("ProductType does not exist.");

            if (!defsTask.Result)
                result.Errors.Add("ProductType has no AttributeDefinitions.");

            result.IsValid = result.Errors.Count == 0;
            return result;
        }
    }
}
