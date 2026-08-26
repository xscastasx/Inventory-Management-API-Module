using FluentValidation;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.AttributeDefinitions;
using InventoryManagement.API.Interfaces.Auth;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Updaters
{
    /// <summary>
    /// Update for Attribute Definition
    /// </summary>
    public class AttributeDefinitionUpdater : 
        EntityUpdater<AttributeDefinition, AttributeDefinitionUpdateDTO>, IAttributeDefinitionUpdater
    {
        #region Fields
        private readonly ServiceHelpers _helper;
        #endregion

        #region Constructor
        public AttributeDefinitionUpdater(AppDbContext db, IValidator<AttributeDefinitionUpdateDTO> validator, IMessageCatalog message, 
            ServiceHelpers helper, ITenantContext tenant)
            : base(db, validator, message, tenant)
        {
            _helper = helper;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Applies updated specific for Attribute Definition
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="dto"></param>
        protected override void ApplyEntitySpecificUpdates(AttributeDefinition entity, AttributeDefinitionUpdateDTO dto)
        {
            if (dto.DataType != null)
                entity.DataType = _helper.MapToEnum(dto.DataType);

            if (dto.IsRequired.HasValue)
                entity.IsRequired = dto.IsRequired.Value;
        }
        #endregion
    }
}
