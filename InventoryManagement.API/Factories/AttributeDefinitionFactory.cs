using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces.AttributeDefinitions;
using InventoryManagement.API.Interfaces.Auth;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Factory
{
    /// <summary>
    /// Factory for Attribute Definition
    /// </summary>
    public class AttributeDefinitionFactory : IAttributeDefinitionFactory
    {
        #region Fields
        private readonly ServiceHelpers _helper;
        private readonly ITenantContext _tenant;
        #endregion

        #region Constructor
        public AttributeDefinitionFactory(ServiceHelpers helper, ITenantContext tenant)
        {
            _helper = helper;
            _tenant = tenant;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Method for user defined Attribute Definitions
        /// </summary>
        /// <param name="dTO"></param>
        /// <returns>An Attribute Definition</returns>
        public AttributeDefinition Create(AttributeDefinitionCreateDTO dTO) 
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

        /// <summary>
        /// Method for System attributes
        /// </summary>
        /// <param name="productTypeId"></param>
        /// <returns></returns>
        public AttributeDefinition CreateSystemDefinition(int productTypeId)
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
        #endregion
    }
}

