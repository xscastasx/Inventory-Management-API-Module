using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.Categories;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Rules
{
    /// <summary>
    /// Rules for the Category entities
    /// </summary>
    public class CategoryRules : ICategoryRules
    {
        #region Fields
        private readonly AppDbContext _db;
        private readonly IMessageCatalog _message;
        #endregion

        #region Constructor
        public CategoryRules(AppDbContext db, IMessageCatalog messageCatalog)
        {
            _db = db;
            _message = messageCatalog;
        }
        #endregion

        #region Methods

        /// <summary>
        /// Checks if the Category name exists
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<bool> CategoryNameExistsAsync(string name)
        {
            return await _db.Categories.AnyAsync(c => c.Name == name);
        }

        /// <summary>
        /// Checks if the Category can be deleted
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        public async Task<bool> CanDeleteAsync(int categoryId) //If Category has no ProductTypes then Category can be deleted
        {
            return !await CategoryHasProductTypes(categoryId);
        }

        /// <summary>
        /// Check if the Category contains any Product Type
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        private async Task<bool> CategoryHasProductTypes(int categoryId) //Returns true if the Category has ANY ProductType
        {
            return await _db.ProductTypes
                .AnyAsync(pt => pt.CategoryId == categoryId);
        }

        /// <summary>
        /// Checks if the Category exists
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> CategoryExistsAsync(int id) //Helper to validate the existence of a Category
        {
            return await _db.Categories.AnyAsync(c => c.Id == id);
        }
        #endregion
    }
}
