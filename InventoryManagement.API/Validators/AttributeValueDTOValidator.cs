using FluentValidation;
using InventoryManagement.API.Models.DTOs.Attributes;

public class AttributeValueDTOValidator : AbstractValidator<AttributeValueDTO>
{
    public AttributeValueDTOValidator()
    {
        RuleFor(x => x.AttributeDefinitionId)
            .GreaterThan(0)
            .WithMessage("AttributeDefinitionId must be greater than 0.");
    }
}
