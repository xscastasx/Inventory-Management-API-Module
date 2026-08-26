using InventoryManagement.API.Interfaces.Auth;
using InventoryManagement.API.Interfaces.ProductTypes;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.ProductType;
using System.Xml.Linq;

namespace InventoryManagement.API.Factory
{
    /// <summary>
    /// Factory for Product Type
    /// </summary>
    public class ProductTypeFactory : IProductTypeFactory
    {
        #region Fields
        private readonly ITenantContext _tenant;
        #endregion

        #region Constructor
        public ProductTypeFactory(ITenantContext tenant)
        {
            _tenant = tenant;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Method for creating a Product Type
        /// </summary>
        /// <param name="dTO"></param>
        /// <returns></returns>
        public ProductType Create(ProductTypeCreateDTO dTO)
        {
            return new ProductType
            {
                Name = dTO.Name,
                CategoryId = dTO.CategoryId,
                ClientId = _tenant.ClientId
            };
        }
        #endregion
    }
}
