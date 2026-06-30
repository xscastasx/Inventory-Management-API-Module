using InventoryManagement.API.Data;
using InventoryManagement.API.Exceptions;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces.AttributeValues;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Services
{
    public class AttributeValueService : IAttributeValueService
    {
        private readonly AppDbContext _db;
        private readonly IAttributeValueBuilder _builder;

        public AttributeValueService(AppDbContext db, IAttributeValueBuilder builder)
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

            ValidateInvalidDefinitions(definitions, dtos);
            ValidateRequiredAttributes(definitions, dtos);

            await RemoveExistingValuesAsync(product.Id);

            var newValues = CreateAttributeValues(definitions, dtos, product.Id);

            await _db.AttributeValues.AddRangeAsync(newValues);

            return newValues;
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
