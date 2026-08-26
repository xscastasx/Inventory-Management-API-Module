using InventoryManagement.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Extensions
{
    /// <summary>
    /// Extension methods for the Result.T class
    /// </summary>
    public static class ResultExtensions
    {
        #region Methods
        /// <summary>
        /// Method that return the correct HttpResponse depending on the Result.T object
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="result"></param>
        /// <returns></returns>
        public static IActionResult ToActionResult<T>(this Result<T> result)
        {
            if (result.IsSuccess)
                return new OkObjectResult(result.Value); //If result has no errors, returns a 200 Ok

            var firstError = result.Errors.First();

            return firstError.Type switch //In case of error, gets the error and wraps the response
            {
                ErrorType.Validation => new BadRequestObjectResult(result.Errors),
                ErrorType.NotFound => new NotFoundObjectResult(result.Errors),
                ErrorType.Conflict => new ConflictObjectResult(result.Errors),
                ErrorType.BusinessRule => new BadRequestObjectResult(result.Errors),
                ErrorType.Unauthorized => new UnauthorizedObjectResult(result.Errors),
                _ => new BadRequestObjectResult(result.Errors)
            };
        }
        #endregion
    }
}
