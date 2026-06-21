using FluentValidation;
using InventoryManagement.API.Models;

namespace InventoryManagement.API.Validators
{
    using FluentValidation;

    public class ProductFilterDTOValidator : AbstractValidator<ProductFilterDTO>
    {
        public ProductFilterDTOValidator()
        {
            // Name
            RuleFor(x => x.Name)
                .NotEmpty().When(x => x.Name != null)
                .WithMessage("Name cannot be an empty string.");

            // Search
            RuleFor(x => x.Search)
                .NotEmpty().When(x => x.Search != null)
                .WithMessage("Search cannot be an empty string.");

            // CategoryId
            RuleFor(x => x.CategoryId)
                .GreaterThan(0).When(x => x.CategoryId.HasValue)
                .WithMessage("CategoryId must be greater than 0.");
        }
    }

}
