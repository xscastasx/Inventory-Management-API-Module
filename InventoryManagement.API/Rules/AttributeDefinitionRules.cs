using InventoryManagement.API.Interfaces.AttributeDefinitions;
using Microsoft.EntityFrameworkCore;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;
using InventoryManagement.API.Interfaces.ProductTypes;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Configuration;

namespace InventoryManagement.API.Rules
{
    public class AttributeDefinitionRules : IAttributeDefinitionRules
    {
        private readonly AppDbContext _db;
        private readonly IProductTypeRules _productTypeRules;
        private readonly IMessageCatalog _message;

        public AttributeDefinitionRules(AppDbContext db, IProductTypeRules productTypeRules, IMessageCatalog messageCatalog)
        {
            _db = db;
            _productTypeRules = productTypeRules;
            _message = messageCatalog;
        }

        public async Task<ValidationResult> ValidateDefinitionForCreationAsync(AttributeDefinitionCreateDTO dTO)
        {
            var result = new ValidationResult();

            var productTypeExists = await _productTypeRules.ProductTypeExistsAsync(dTO.ProductTypeId);
            var nameExists = await AttributeNameExistsAsync(dTO.ProductTypeId, dTO.Name);

            if (!productTypeExists)
                result.Errors.Add(_message.EntityNotExists("Product type"));

            if (nameExists)
                result.Errors.Add(_message.EntityNameExists("Attribute definition"));

            result.IsValid = result.Errors.Count == 0;
            return result;
        }

        public async Task<bool> AttributeNameExistsAsync(int productTypeId, string name, int? excludeId = null)
        {
            return await _db.AttributeDefinitions.AnyAsync(d =>
                d.ProductTypeId == productTypeId &&
                d.Name == name &&
                (excludeId == null || d.Id != excludeId));
        }

        public async Task<DeleteDefinitionResult> CanDeleteAsync(int id)
        {
            if (await IsSystemDefinitionAsync(id))
                return DeleteDefinitionResult.IsSystem;
            
            if (await HasAssignedValuesAsync(id))
                return DeleteDefinitionResult.HasAssignedValues;

            return DeleteDefinitionResult.CanDelete;
        }

        private async Task<bool> IsSystemDefinitionAsync(int id)
        {
            var def = await _db.AttributeDefinitions.FindAsync(id);
            if (def.IsSystem)
                return true;

            return false;
        }
        private async Task<bool> HasAssignedValuesAsync(int attributeDefinitionId) //Prevents delete if there is at least 1 value assigned
        {
            return await _db.AttributeValues
                .AnyAsync(v => v.AttributeDefinitionId == attributeDefinitionId);
        }

    }
}
