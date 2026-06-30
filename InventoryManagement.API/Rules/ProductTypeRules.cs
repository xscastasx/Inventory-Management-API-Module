using InventoryManagement.API.Data;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.Categories;
using InventoryManagement.API.Interfaces.ProductTypes;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Rules
{
    public class ProductTypeRules : IProductTypeRules
    {
        private readonly AppDbContext _db;
        private readonly ICategoryRules _categoryRules;
        private readonly IMessageCatalog _message;

        public ProductTypeRules(AppDbContext db, ICategoryRules categoryRules, IMessageCatalog messageCatalog)
        {
            _db = db;
            _categoryRules = categoryRules;
            _message = messageCatalog;
        }

        public async Task<ValidationResult> ValidateProductTypeCreationAsync(ProductTypeCreateDTO dTO)
        {
            var result = new ValidationResult();

            var nameExists = await ProductTypeNameExistsAsync(dTO.Name);
            var categoryExists = await _categoryRules.CategoryExistsAsync(dTO.CategoryId);

            if (nameExists)
                result.Errors.Add(_message.EntityNameExists("Category"));

            if (!categoryExists)
                result.Errors.Add(_message.EntityNotExists("category"));

            result.IsValid = result.Errors.Count == 0;

            return result;
        }

        public async Task<bool> CanDeleteAsync(int productTypeId) //Returns true if the ProductType has no Products, allowing delete
        {
            if (await ProductTypeHasProducts(productTypeId))
                return false;

            return true;
        }

        private async Task<bool> ProductTypeHasProducts(int productTypeId) //Returns true if the ProductType has Products
        {
            return await _db.Products
                .AnyAsync(p => p.ProductTypeId == productTypeId);
        }

        public async Task<bool> ProductTypeExistsAsync(int id) //Helper to validate the existence of a ProductType
        {
            return await _db.ProductTypes.AnyAsync(t => t.Id == id);
        }
        public async Task<bool> ProductTypeNameExistsAsync(string name)
        {
            return await _db.ProductTypes
                .AnyAsync(x => x.Name == name);
        }
        public async Task<bool> ProductTypeHasDefinitionsAsync(int id) //Helper to validate if a ProductType has any AttributeDefinition assigned
        {
            return await _db.ProductTypes
                .Where(pt => pt.Id == id)
                .AnyAsync(pt => pt.AttributeDefinitions.Any());
        }
    }

}
