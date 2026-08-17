using InventoryManagement.API.Configuration;
using InventoryManagement.API.Exceptions;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.AttributeValues;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Services
{
    public class AttributeValueService : BaseService, IAttributeValueService
    {
        private readonly AppDbContext _db;
        private readonly IAttributeValueBuilder _builder;

        public AttributeValueService(AppDbContext db, IAttributeValueBuilder builder, IMessageCatalog message, ServiceHelpers helper) 
            : base(db, message, helper)
        {
            _db = db;
            _builder = builder;
        }

        //Create
        public async Task<List<AttributeValue>> CreateAttributeValuesAsync(Product product, List<AttributeValueDTO> dtos)
        {
            var definitions = await LoadDefinitionsAsync(product.ProductTypeId);

            ValidateInvalidDefinitions(definitions, dtos);
            ValidateRequiredAttributes(definitions, dtos);

            var newValues = CreateAttributeValues(definitions, dtos, product.Id);

            await _db.AttributeValues.AddRangeAsync(newValues);

            return newValues;
        }

        public async Task<List<AttributeValue>> UpdateAttributeValuesAsync(Product product, List<AttributeValueDTO> dtos)
        {
            var definitions = await LoadDefinitionsAsync(product.ProductTypeId);

            // Validate that all provided DTOs reference valid definitions for this product type.
            ValidateInvalidDefinitions(definitions, dtos);

            // Treat updates as partial/upsert: update existing values and add new ones for provided DTOs.
            var dtoDefIds = dtos.Select(d => d.AttributeDefinitionId).ToList();

            var existingValues = await _db.AttributeValues
                .Where(av => av.ProductId == product.Id && dtoDefIds.Contains(av.AttributeDefinitionId))
                .ToListAsync();

            var result = new List<AttributeValue>();

            foreach (var dto in dtos)
            {
                // Ensure the definition exists in the loaded definitions (ValidateInvalidDefinitions already checked ids exist)
                var def = definitions.Single(d => d.Id == dto.AttributeDefinitionId);

                var existing = existingValues.SingleOrDefault(ev => ev.AttributeDefinitionId == dto.AttributeDefinitionId);
                if (existing != null)
                {
                    // Use builder to assign typed value according to the definition
                    _builder.AssignTypedValue(def, dto, existing);
                    result.Add(existing);
                }
                else
                {
                    var newVal = new AttributeValue
                    {
                        ProductId = product.Id,
                        AttributeDefinitionId = dto.AttributeDefinitionId,
                    };

                    _builder.AssignTypedValue(def, dto, newVal);

                    result.Add(newVal);
                    await _db.AttributeValues.AddAsync(newVal);
                }
            }

            // Ensure the in-memory Product entity's AttributeValues collection reflects these changes
            if (product.AttributeValues != null)
            {
                foreach (var updated in result)
                {
                    var local = product.AttributeValues.SingleOrDefault(av => av.AttributeDefinitionId == updated.AttributeDefinitionId);
                    if (local != null)
                    {
                        local.Value = updated.Value;
                        local.ValueNumber = updated.ValueNumber;
                        local.ValueBoolean = updated.ValueBoolean;
                        local.ValueDate = updated.ValueDate;
                    }
                    else
                    {
                        product.AttributeValues.Add(updated);
                    }
                }
            }

            return result;
        }
        private async Task<List<AttributeDefinition>> LoadDefinitionsAsync(int productTypeId)
        {
            return await _db.AttributeDefinitions
                .Where(d => d.ProductTypeId == productTypeId)
                .ToListAsync();
        }

        private void ValidateInvalidDefinitions(List<AttributeDefinition> definitions, List<AttributeValueDTO> dtos)
        {
            var invalidIds = dtos
                .Where(dto => !definitions.Any(d => d.Id == dto.AttributeDefinitionId))
                .Select(dto => dto.AttributeDefinitionId)
                .ToList();

            if (invalidIds.Any())
                throw new BadRequestException(
                    $"Invalid AttributeDefinitionIds: {string.Join(", ", invalidIds)}");
        }

        private void ValidateRequiredAttributes(List<AttributeDefinition> definitions, List<AttributeValueDTO> dtos)
        {
            var missingRequired = definitions
                .Where(d => d.IsRequired)
                .Where(d => !dtos.Any(dto => dto.AttributeDefinitionId == d.Id))
                .Select(d => d.Name)
                .ToList();

            if (missingRequired.Any())
                throw new BadRequestException(
                    $"Missing required attributes: {string.Join(", ", missingRequired)}");
        }

        private async Task RemoveExistingValuesAsync(int productId)
        {
            var existingValues = await _db.AttributeValues
                .Where(v => v.ProductId == productId)
                .ToListAsync();

            _db.AttributeValues.RemoveRange(existingValues);
        }
        private List<AttributeValue> CreateAttributeValues(List<AttributeDefinition> definitions, List<AttributeValueDTO> dtos,
            int productId)
        {
            var result = new List<AttributeValue>();

            foreach (var def in definitions)
            {
                var dto = dtos.FirstOrDefault(x => x.AttributeDefinitionId == def.Id);
                if (dto == null)
                    continue; // optional attribute

                var value = new AttributeValue
                {
                    AttributeDefinitionId = def.Id,
                    ProductId = productId
                };

                _builder.AssignTypedValue(def, dto, value);

                result.Add(value);
            }

            return result;
        }
        

    }
}
