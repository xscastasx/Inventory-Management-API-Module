#region Using
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using FluentValidation.Results;
#endregion

namespace InventoryManagement.API.Helpers
{
    public class ServiceHelpers
    {
        #region Fields
        private readonly AppDbContext _db;
        private readonly IMessageCatalog _message;
        #endregion

        #region Constructor
        public ServiceHelpers(AppDbContext db, IMessageCatalog messageCatalog)
        {
            _db = db;
            _message = messageCatalog;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Method for mapping the DataType from string to the respective EnumDataType
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public AttributeDataType MapToEnum(string type)
        {
            return type.Trim().ToLower() switch
            {
                "text" => AttributeDataType.Text,
                "number" => AttributeDataType.Number,
                "decimal" => AttributeDataType.Decimal,
                "yesno" => AttributeDataType.Boolean,
                "boolean" => AttributeDataType.Boolean,
                "date" => AttributeDataType.Date,
                "dropdown" => AttributeDataType.Dropdown,
                _ => throw new ArgumentException($"Invalid attribute data type: {type}")
            };
        }
        /// <summary>
        /// Method for converting the IEnumerable Error erros to a Result.T.Failure.LIST
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="errors"></param>
        /// <returns></returns>
        private Result<T> ValidationFailure<T>(IEnumerable<Error> errors)
        {
            return Result<T>.Failure(errors.ToList());
        }

        /// <summary>
        /// Method that calls the whole ValidationResult from FluentValidation to domain Result.T
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="validation"></param>
        /// <returns></returns>
        public Result<T> ValidationFailureFromFluent<T>(ValidationResult validation)
        {
            return ValidationFailure<T>(ToDomainErrors(validation.Errors));
        }

        /// <summary>
        /// Method that wraps ValidationFailure to Error
        /// </summary>
        /// <param name="failures"></param>
        /// <returns>IEnumerable.Error</returns>
        private IEnumerable<Error> ToDomainErrors(IEnumerable<ValidationFailure> failures)
        {
            return failures.Select(f =>
                Error.Validation(
                    f.ErrorCode ?? "Validation.Error",
                    f.ErrorMessage
                )
            );
        }
        #endregion
    }
}
