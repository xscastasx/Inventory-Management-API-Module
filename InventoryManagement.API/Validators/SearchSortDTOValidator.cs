using FluentValidation;
using InventoryManagement.API.Models.DTOs.Search;

namespace InventoryManagement.API.Validators
{
    /// <summary>
    /// Fluent Validation for Search Sort DTO
    /// </summary>
    public class SearchSortDTOValidator : AbstractValidator<SearchSortDTO>
    {
        #region Fields
        private static readonly string[] AllowedSortFields =
        {
        "name",
        "category",
        "producttype",
        "product",
        "definition"
        };
        #endregion

        #region Constructor
        public SearchSortDTOValidator()
        {
            RuleFor(x => x.SortBy)
                .Must(sortBy => string.IsNullOrWhiteSpace(sortBy) || AllowedSortFields.Contains(sortBy.ToLower()))
                .WithMessage($"SortBy must be one of: {string.Join(", ", AllowedSortFields)}");

            RuleFor(x => x.SortDescending)
                .NotNull()
                .WithMessage("SortDescending must be specified.");
        }
        #endregion
    }
}
