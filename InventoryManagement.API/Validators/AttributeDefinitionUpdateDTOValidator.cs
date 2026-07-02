using FluentValidation;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.AttributeDefinitions;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;
using System.Data;

namespace InventoryManagement.API.Validators
{
    public class AttributeDefinitionUpdateDTOValidator : AbstractValidator<AttributeDefinitionUpdateDTO>
    {
        private readonly IMessageCatalog _message;
        private readonly IAttributeDefinitionRules _rules;

        public AttributeDefinitionUpdateDTOValidator(IMessageCatalog messageCatalog, IAttributeDefinitionRules attributeDefinitionRules)
        {
            _message = messageCatalog;
            _rules = attributeDefinitionRules;

            // -----------------------------
            // NAME (optional update)
            // -----------------------------
            When(x => x.Name is not null, () =>
            {
                RuleFor(x => x.Name)
                    .NotEmpty()
                        .WithErrorCode("AttributeDefinition.Name.Empty")
                        .WithMessage(_message.EmptyString("AttributeDefinition"))

                    .MustAsync(async (dto, name, ct) =>
                    {
                        return !await _rules.AttributeNameExistsAsync(
                            dto.ProductTypeId,
                            name,
                            dto.Id
                        );
                    })
                        .WithErrorCode("AttributeDefinition.Name.Exists")
                        .WithMessage(_message.EntityNameExists("AttributeDefinition"));
            });

            // -----------------------------
            // DATATYPE (optional update)
            // -----------------------------
            When(x => x.DataType is not null, () =>
            {
                RuleFor(x => x.DataType)
                    .Must(value => Enum.TryParse<AttributeDataType>(value, true, out _))
                        .WithErrorCode("AttributeDefinition.DataType.Invalid")
                        .WithMessage(_message.InvalidEnum("Attribute data"));
            });

            // -----------------------------
            // IS REQUIRED (optional update)
            // -----------------------------
            When(x => x.IsRequired.HasValue, () =>
            {
                RuleFor(x => x.IsRequired)
                    .NotNull()
                        .WithErrorCode("AttributeDefinition.IsRequired.Null")
                        .WithMessage(_message.EmptyString("Attribute definition"));
            });
        }

    }
}
