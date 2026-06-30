using FluentValidation;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Validators
{
    public class AttributeDefinitionUpdateDTOValidator : AbstractValidator<AttributeDefinitionUpdateDTO>
    {
        private readonly IMessageCatalog _message;

        public AttributeDefinitionUpdateDTOValidator(IMessageCatalog messageCatalog)
        {
            _message = messageCatalog;

            When(x => x.Name is not null, () =>
            {
                RuleFor(x => x.Name)
                    .NotEmpty().WithErrorCode("AttributeDefinition.Name.Empty")
                    .WithMessage(_message.EmptyString("AttributeDefinition"));
            });
        }

    }
}
