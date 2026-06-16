using FluentValidation;
using InventoryManagement.API.Models;

namespace InventoryManagement.API.Validators
{
    public class ProductSortDTOValidator : AbstractValidator<ProductSortDTO>
    {
        private static readonly string[] AllowedSortFields =
            { "name", "price", "stock", "category" };

        public ProductSortDTOValidator()
        {
            RuleFor(x => x.SortBy)
                .Must(x => string.IsNullOrWhiteSpace(x) || AllowedSortFields.Contains(x.ToLower()))
                .WithMessage($"SortBy must be one of: {string.Join(", ", AllowedSortFields)}");
        }
    }

}
