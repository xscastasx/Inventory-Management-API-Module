using InventoryManagement.API.Data;
using InventoryManagement.API.Exceptions;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Services
{
    public class AttributeValueService : IAttributeValueService
    {
        private readonly AppDbContext _db;

        public AttributeValueService(AppDbContext db)
        {
            _db = db;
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

                AssignTypedValue(def, dto, value);

                result.Add(value);
            }

            return result;
        }
        private void AssignTypedValue(AttributeDefinition def, AttributeValueDTO dto, AttributeValue value)
        {
            switch (def.DataType)
            {
                case AttributeDataType.Text:
                case AttributeDataType.Dropdown:
                    value.Value = dto.Value;
                    break;

                case AttributeDataType.Number:
                case AttributeDataType.Decimal:
                    if (!decimal.TryParse(dto.Value, out var number))
                        throw new BadRequestException(
                            $"Attribute '{def.Name}' requires a numeric/decimal value. Received '{dto.Value}'.");
                    value.ValueNumber = number;
                    break;

                case AttributeDataType.Boolean:
                    if (!bool.TryParse(dto.Value, out var boolean))
                        throw new BadRequestException(
                            $"Attribute '{def.Name}' requires a boolean value (true/false). Received '{dto.Value}'.");
                    value.ValueBoolean = boolean;
                    break;

                case AttributeDataType.Date:
                    if (!DateTime.TryParse(dto.Value, out var date))
                        throw new BadRequestException(
                            $"Attribute '{def.Name}' requires a valid date. Received '{dto.Value}'.");
                    value.ValueDate = date;
                    break;

                default:
                    throw new NotSupportedException($"Unsupported data type: {def.DataType}");
            }
        }

    }
}
