using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using FluentValidation.Results;

namespace InventoryManagement.API.Helpers
{
    public class ServiceHelpers
    {
        private readonly AppDbContext _db;
        private readonly IMessageCatalog _message;

        public ServiceHelpers(AppDbContext db, IMessageCatalog messageCatalog)
        {
            _db = db;
            _message = messageCatalog;
        }

        public AttributeDataType MapToEnum(string type) //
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
        private Result<T> ValidationFailure<T>(IEnumerable<Error> errors)
        {
            return Result<T>.Failure(errors.ToList());
        }

        public Result<T> ValidationFailureFromFluent<T>(ValidationResult validation)
        {
            return ValidationFailure<T>(ToDomainErrors(validation.Errors));
        }


        private IEnumerable<Error> ToDomainErrors(IEnumerable<ValidationFailure> failures)
        {
            return failures.Select(f =>
                Error.Validation(
                    f.ErrorCode ?? "Validation.Error",
                    f.ErrorMessage
                )
            );
        }
    }
}
