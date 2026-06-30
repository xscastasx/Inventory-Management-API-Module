using InventoryManagement.API.Interfaces.ProductTypes;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using System.Xml.Linq;

namespace InventoryManagement.API.Factory
{
    public class ProductTypeFactory : IProductTypeFactory
    {
        public ProductType Create(ProductTypeCreateDTO dTO) //Factory to handle ProductType creation
        {
            return new ProductType
            {
                Name = dTO.Name,
                CategoryId = dTO.CategoryId,
            };
        }
    }
}
