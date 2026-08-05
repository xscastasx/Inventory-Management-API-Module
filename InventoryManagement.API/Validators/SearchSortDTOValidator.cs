using FluentValidation;
using InventoryManagement.API.Models.DTOs.Search;

namespace InventoryManagement.API.Validators
{
    public class SearchSortDTOValidator : AbstractValidator<SearchSortDTO>
    {
        private static readonly string[] AllowedSortFields =
        {
        "name",
        "category",
        "producttype"
    };

        public SearchSortDTOValidator()
        {
            RuleFor(x => x.SortBy)
                .Must(sortBy => string.IsNullOrWhiteSpace(sortBy) || AllowedSortFields.Contains(sortBy.ToLower()))
                .WithMessage($"SortBy must be one of: {string.Join(", ", AllowedSortFields)}");

            RuleFor(x => x.SortDescending)
                .NotNull()
                .WithMessage("SortDescending must be specified.");
        }
    }
}
