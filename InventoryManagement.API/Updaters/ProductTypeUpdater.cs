using FluentValidation;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.Auth;
using InventoryManagement.API.Interfaces.ProductTypes;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Categories;
using InventoryManagement.API.Models.DTOs.ProductType;

namespace InventoryManagement.API.Updaters
{
    /// <summary>
    /// Updater for Product Type
    /// </summary>
    public class ProductTypeUpdater : EntityUpdater<ProductType, ProductTypeUpdateDTO>, IProductTypeUpdater
    {
        #region Constructor
        public ProductTypeUpdater(AppDbContext db, IValidator<ProductTypeUpdateDTO> validator, IMessageCatalog message,
            ITenantContext tenant)
            : base(db, validator, message, tenant)
        {
        }
        #endregion

        #region Methods
        /// <summary>
        /// Appplies updates specific to Product Type
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="dto"></param>
        protected override void ApplyEntitySpecificUpdates(ProductType entity, ProductTypeUpdateDTO dto)
        {
            // Nothing yet — Category only has Name for now.
            // BaseUpdater already handles Name updates.
        }
        #endregion
    }
}
