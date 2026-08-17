using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces.AttributeDefinitions;
using InventoryManagement.API.Interfaces.Auth;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Factory
{
    public class AttributeDefinitionFactory : IAttributeDefinitionFactory
    {
        private readonly ServiceHelpers _helper;
        private readonly ITenantContext _tenant;

        public AttributeDefinitionFactory(ServiceHelpers helper, ITenantContext tenant)
        {
            _helper = helper;
            _tenant = tenant;
        }
        public AttributeDefinition Create(AttributeDefinitionCreateDTO dTO) //This method is for User-Created Attributes
        {
            return new AttributeDefinition
            {
                Name = dTO.Name,
                DataType = _helper.MapToEnum(dTO.DataType),
                IsRequired = dTO.IsRequired,
                MinValue = dTO.MinValue,
                MaxValue = dTO.MaxValue,
                ProductTypeId = dTO.ProductTypeId,
                ClientId = _tenant.ClientId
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
                MinValue = 0,
                ClientId= _tenant.ClientId
            };
        }


    }
}

