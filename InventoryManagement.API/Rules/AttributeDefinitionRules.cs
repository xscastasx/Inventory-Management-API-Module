using InventoryManagement.API.Data;
using InventoryManagement.API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Rules
{
    public class AttributeDefinitionRules : IAttributeDefinitionRules
    {
        private readonly AppDbContext _db;

        public AttributeDefinitionRules(AppDbContext db)
        {
            _db = db;
        }
        public async Task<bool> NameExistsAsync(string name, int productTypeId, int excludeId)
        {
            return await _db.AttributeDefinitions.AnyAsync(d => d.ProductTypeId == productTypeId &&
                               d.Name == name &&
                               d.Id != excludeId);
        }

        public async Task<bool> HasAssignedValuesAsync(int attributeDefinitionId)
        {
            return await _db.AttributeValues
                .AnyAsync(v => v.AttributeDefinitionId == attributeDefinitionId);
        }

    }
}
