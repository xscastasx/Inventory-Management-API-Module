using InventoryManagement.API.Data;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.Categories;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Rules
{
    public class CategoryRules : ICategoryRules
    {
        private readonly AppDbContext _db;
        private readonly IMessageCatalog _message;

        public CategoryRules(AppDbContext db, IMessageCatalog messageCatalog)
        {
            _db = db;
            _message = messageCatalog;
        }

        public async Task<ValidationResult> ValidateCategoryForCreationAsync(CategoryCreateDTO dTO)
        {
            var result = new ValidationResult();

            var nameExists = await CategoryNameExistsAsync(dTO.Name);

            if (nameExists)
                result.Errors.Add(_message.EntityNameExists("Category"));

            result.IsValid = result.Errors.Count == 0;
                return result;
        }

        public async Task<bool> CategoryNameExistsAsync(string name)
        {
            return await _db.Categories.AnyAsync(c => c.Name == name);
        }
        public async Task<bool> CanDeleteAsync(int categoryId) //If Category has no ProductTypes then Category can be deleted
        {
            return !await CategoryHasProductTypes(categoryId);
        }

        private async Task<bool> CategoryHasProductTypes(int categoryId) //Returns true if the Category has ANY ProductType
        {
            return await _db.ProductTypes
                .AnyAsync(pt => pt.CategoryId == categoryId);
        }

        public async Task<bool> CategoryExistsAsync(int id) //Helper to validate the existence of a Category
        {
            return await _db.Categories.AnyAsync(c => c.Id == id);
        }


    }
}
