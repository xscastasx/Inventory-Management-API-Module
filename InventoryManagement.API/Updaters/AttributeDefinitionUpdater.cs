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
    public class AttributeDefinitionUpdater : 
        EntityUpdater<AttributeDefinition, AttributeDefinitionUpdateDTO>, IAttributeDefinitionUpdater
    {
        private readonly ServiceHelpers _helper;
        public AttributeDefinitionUpdater(AppDbContext db, IValidator<AttributeDefinitionUpdateDTO> validator, IMessageCatalog message, 
            ServiceHelpers helper, ITenantContext tenant)
            : base(db, validator, message, tenant)
        {
            _helper = helper;
        }

        protected override void ApplyEntitySpecificUpdates(AttributeDefinition entity, AttributeDefinitionUpdateDTO dto)
        {
            if (dto.DataType != null)
                entity.DataType = _helper.MapToEnum(dto.DataType);

            if (dto.IsRequired.HasValue)
                entity.IsRequired = dto.IsRequired.Value;
        }
    }

}
