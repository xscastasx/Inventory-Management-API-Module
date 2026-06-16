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

            // Price range
            RuleFor(x => x)
                .Must(x => !(x.MinPrice.HasValue && x.MaxPrice.HasValue) || x.MinPrice <= x.MaxPrice)
                .WithMessage("MinPrice cannot be greater than MaxPrice.");

            // Stock range
            RuleFor(x => x)
                .Must(x => !(x.MinStock.HasValue && x.MaxStock.HasValue) || x.MinStock <= x.MaxStock)
                .WithMessage("MinStock cannot be greater than MaxStock.");
        }
    }

}
