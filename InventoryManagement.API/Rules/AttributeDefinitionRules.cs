using InventoryManagement.API.Interfaces.AttributeDefinitions;
using Microsoft.EntityFrameworkCore;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.DTOs.Attributes;
using InventoryManagement.API.Interfaces.ProductTypes;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Configuration;
using Microsoft.EntityFrameworkCore.Metadata;
using InventoryManagement.API.Interfaces.Auth;

namespace InventoryManagement.API.Rules
{
    /// <summary>
    /// Rules for Atrribute Definitions entities
    /// </summary>
    public class AttributeDefinitionRules : IAttributeDefinitionRules
    {
        #region Fields
        private readonly AppDbContext _db;
        private readonly IProductTypeRules _productTypeRules;
        private readonly IMessageCatalog _message;
        private readonly ITenantContext _tenant;
        #endregion

        #region Constructor
        public AttributeDefinitionRules(AppDbContext db, IProductTypeRules productTypeRules, IMessageCatalog messageCatalog,
            ITenantContext tenant)
        {
            _db = db;
            _productTypeRules = productTypeRules;
            _message = messageCatalog;
            _tenant = tenant;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Checks the existence of a said Definition inside the current Tenant DB
        /// </summary>
        /// <param name="productTypeId"></param>
        /// <param name="name"></param>
        /// <param name="tenantId"></param>
        /// <param name="excludeId"></param>
        /// <returns></returns>
        public async Task<bool> AttributeNameExistsAsync(int productTypeId, string name, Guid tenantId, int? excludeId = null)
        {
            return await _db.AttributeDefinitions.AnyAsync(d =>
                d.ProductTypeId == productTypeId &&
                d.Name == name &&
                d.ClientId == tenantId &&
                (excludeId == null || d.Id != excludeId));
        }

        /// <summary>
        /// Checks if a Definition can be deleted after a series of logical checks
        /// </summary>
        /// <param name="id"></param>
        /// <returns>A DeleteDefinitionResult enum</returns>
        public async Task<DeleteDefinitionResult> CanDeleteAsync(int id)
        {
            if (await IsSystemDefinitionAsync(id))
                return DeleteDefinitionResult.IsSystem;
            
            if (await HasAssignedValuesAsync(id))
                return DeleteDefinitionResult.HasAssignedValues;

            return DeleteDefinitionResult.CanDelete;
        }

        /// <summary>
        /// Check if the definitions is system defined
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private async Task<bool> IsSystemDefinitionAsync(int id)
        {
            var def = await _db.AttributeDefinitions.FindAsync(id);
            if (def.IsSystem)
                return true;

            return false;
        }
        /// <summary>
        /// Checks if the definition has values assigned
        /// </summary>
        /// <param name="attributeDefinitionId"></param>
        /// <returns></returns>
        private async Task<bool> HasAssignedValuesAsync(int attributeDefinitionId) //Prevents delete if there is at least 1 value assigned
        {
            return await _db.AttributeValues
                .AnyAsync(v => v.AttributeDefinitionId == attributeDefinitionId);
        }
        #endregion
    }
}
