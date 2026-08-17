using InventoryManagement.API.Interfaces.Auth;
using InventoryManagement.API.Interfaces.ProductTypes;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using System.Xml.Linq;

namespace InventoryManagement.API.Factory
{
    public class ProductTypeFactory : IProductTypeFactory
    {
        private readonly ITenantContext _tenant;
        public ProductTypeFactory(ITenantContext tenant)
        {
            _tenant = tenant;
        }

        public ProductType Create(ProductTypeCreateDTO dTO) //Factory to handle ProductType creation
        {
            return new ProductType
            {
                Name = dTO.Name,
                CategoryId = dTO.CategoryId,
                ClientId = _tenant.ClientId
            };
        }
    }
}
