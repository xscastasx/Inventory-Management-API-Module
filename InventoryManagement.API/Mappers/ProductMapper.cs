using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Mappers
{
    public static class ProductMapper
    {
        public static ProductReadDTO ToReadDTO(Product p)
        {
            return new ProductReadDTO
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock,

                CategoryName = p.Category?.Name ?? "",
                ProductTypeName = p.ProductType?.Name ?? "",

                Attributes = p.AttributeValues.Select(av => new AttributeReadDTO
                {
                    AttributeDefinitionId = av.AttributeDefinitionId,
                    Name = av.AttributeDefinition.Name,
                    DataType = av.AttributeDefinition.DataType,

                    Value = av.Value,
                    ValueNumber = av.ValueNumber,
                    ValueBoolean = av.ValueBoolean,
                    ValueDate = av.ValueDate
                }).ToList()
            };
        }
        public static Product ToEntity(ProductCreateDTO model, List<AttributeDefinition> definitions)
        {
            return new Product
            {
                Name = model.Name,
                Price = model.Price,
                Stock = model.Stock,
                CategoryId = model.CategoryId,
                ProductTypeId = model.ProductTypeId,

                AttributeValues = model.Attributes.Select(dto =>
                {
                    var def = definitions.First(d => d.Id == dto.AttributeDefinitionId);

                    var av = new AttributeValue
                    {
                        AttributeDefinitionId = dto.AttributeDefinitionId
                    };

                    switch (def.DataType)
                    {
                        case AttributeDataType.Text:
                        case AttributeDataType.Dropdown:
                            av.Value = dto.Value;
                            break;

                        case AttributeDataType.Number:
                        case AttributeDataType.Decimal:
                            av.ValueNumber = decimal.Parse(dto.Value);
                            break;

                        case AttributeDataType.Boolean:
                            av.ValueBoolean = bool.Parse(dto.Value);
                            break;

                        case AttributeDataType.Date:
                            av.ValueDate = DateTime.Parse(dto.Value);
                            break;
                    }

                    return av;
                }).ToList()
            };
        }

    }
}