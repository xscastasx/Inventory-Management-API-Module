using InventoryManagement.API.Models.Domain;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Extensions
{
    public static class ResultExtensions
    {
        public static IActionResult ToActionResult<T>(this Result<T> result)
        {
            if (result.IsSuccess)
                return new OkObjectResult(result.Value);

            var firstError = result.Errors.First();

            return firstError.Type switch
            {
                ErrorType.Validation => new BadRequestObjectResult(result.Errors),
                ErrorType.NotFound => new NotFoundObjectResult(result.Errors),
                ErrorType.Conflict => new ConflictObjectResult(result.Errors),
                ErrorType.BusinessRule => new BadRequestObjectResult(result.Errors),
                _ => new BadRequestObjectResult(result.Errors)
            };
        }
    }
}
