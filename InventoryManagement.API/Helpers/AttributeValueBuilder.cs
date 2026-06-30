using InventoryManagement.API.Exceptions;
using InventoryManagement.API.Interfaces.AttributeValues;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Helpers
{
    public class AttributeValueBuilder : IAttributeValueBuilder
    {
        public void AssignTypedValue(AttributeDefinition def, AttributeValueDTO dto, AttributeValue value)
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
