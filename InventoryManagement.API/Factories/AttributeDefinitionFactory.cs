using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces.AttributeDefinitions;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Factory
{
    public class AttributeDefinitionFactory : IAttributeDefinitionFactory
    {
        private readonly ServiceHelpers _helper;

        public AttributeDefinitionFactory(ServiceHelpers helper)
        {
            _helper = helper;
        }
        public AttributeDefinition Create(AttributeDefinitionCreateDTO dTO) //This method is for User-Created Attributes
        {
            return new AttributeDefinition
            {
                Name = dTO.Name,
                DataType = _helper.MapToEnum(dTO.DataType),
                IsRequired = dTO.IsRequired,
                Options = dTO.Options,
                MinValue = dTO.MinValue,
                MaxValue = dTO.MaxValue,
                ProductTypeId = dTO.ProductTypeId,
                Unit = dTO.Unit,
            };
        }
        public AttributeDefinition CreateSystemStock(int productTypeId) //For now this is only for System-Defined Attribute Stock
        {
            return new AttributeDefinition
            {
                Name = "Stock",
                DataType = AttributeDataType.Number,
                ProductTypeId = productTypeId,
                IsRequired = true,
                IsEditable = false,
                IsSystem = true,
            };
        }


    }
}

