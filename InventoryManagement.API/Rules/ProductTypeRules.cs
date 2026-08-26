using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.Categories;
using InventoryManagement.API.Interfaces.ProductTypes;
using InventoryManagement.API.Validators;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Rules
{
    /// <summary>
    /// Class for enforcing Product Type rules
    /// </summary>
    public class ProductTypeRules : IProductTypeRules
    {
        #region Fields
        private readonly AppDbContext _db;
        private readonly ICategoryRules _categoryRules;
        private readonly IMessageCatalog _message;
        private readonly ProductTypeCreateDTOValidator _validator;
        #endregion

        #region Constructor
        public ProductTypeRules(AppDbContext db, ICategoryRules categoryRules, IMessageCatalog messageCatalog,
            ProductTypeCreateDTOValidator validator)
        {
            _db = db;
            _categoryRules = categoryRules;
            _message = messageCatalog;
            _validator = validator;
        }
        #endregion

        #region Methods

        /// <summary>
        /// Method for allowing or not the deletion of a Product Type
        /// </summary>
        /// <param name="productTypeId"></param>
        /// <returns>A True bool if the ProducType has no Products</returns>
        public async Task<bool> CanDeleteAsync(int productTypeId)
        {
            if (await ProductTypeHasProducts(productTypeId))
                return false;

            return true;
        }

        /// <summary>
        /// Method for getting wether or not the Product Typa has Products
        /// </summary>
        /// <param name="productTypeId"></param>
        /// <returns>Return true if the Product Type has Products</returns>
        private async Task<bool> ProductTypeHasProducts(int productTypeId)
        {
            return await _db.Products
                .AnyAsync(p => p.ProductTypeId == productTypeId);
        }

        /// <summary>
        /// Method for validating if a Product Type exists with a given Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Return true if the Id already exists in the Db</returns>
        public async Task<bool> ProductTypeExistsAsync(int id)
        {
            return await _db.ProductTypes.AnyAsync(t => t.Id == id);
        }

        /// <summary>
        /// Method for validating if the Product Type name already exists
        /// </summary>
        /// <param name="name"></param>
        /// <returns>Return true if name already existss in the Db</returns>
        public async Task<bool> ProductTypeNameValidatoionAsync(string name)
        {
            return await _db.ProductTypes
                .AnyAsync(x => x.Name == name);
        }

        /// <summary>
        /// Method for getting if the Product Type has at least 1 Attribute Definition
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Return true if the Product Type has Attribute Definitions</returns>
        public async Task<bool> ProductTypeHasDefinitionsAsync(int id)
        {
            return await _db.ProductTypes
    .AnyAsync(pt => pt.Id == id && pt.AttributeDefinitions.Any());

        }

        /// <summary>
        /// Checks if the Product Type belongs to the Tenant
        /// </summary>
        /// <param name="productTypeId"></param>
        /// <param name="clientId"></param>
        /// <returns>Return true if the Product Type belongs to the Tenant</returns>
        public async Task<bool> ProductTypeBelongsToTenantAsync(int productTypeId, Guid clientId)
        {
            return await _db.ProductTypes
                .AnyAsync(pt => pt.Id == productTypeId && pt.ClientId == clientId);
        }
        #endregion
    }
}
