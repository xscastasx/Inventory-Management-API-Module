using InventoryManagement.API.Interfaces;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace InventoryManagement.API.Models
{
    /// <summary>
    /// Message catalog in English
    /// </summary>
    public class MessageCatalog : IMessageCatalog
    {
        #region Methods
        public string EntityNotExists(string entity) =>
            $"No {entity} exists.";

        public string EntityNameExists(string entity) =>
            $"{entity} with that name already exists.";
        public string NotFound(string entity) =>
        $"{entity} not found.";

        public string SystemCannotDelete(string entity) =>
        $"{entity} cannot be deleted because it is a system {entity}.";

        public string SystemCannotChange(string entity) =>
        $"This {entity} cannot be changed becautse it is a system {entity}.";

        public string HasAssignedValues(string entityA, string entityB) =>
        $"{entityA} cannot be deleted because it has {entityB}.";

        public string NoEntityWithEntity(string entityA, string entityB) =>
        $"No {entityA} with that {entityB} found.";
        public string EntityWithEntityName(string entityA, string entityB) =>
        $"{entityA} name for this {entityB} already exists.";

        public string EntityWithNoEntity(string entityA, string entityB) =>
            $"{entityA} has no {entityB}.";

        public string EmptyString(string entity) =>
            $"{entity} cannot be empty";

        public string EmptyId(string entity) =>
            $"{entity} Id cannot be empty";
        public string NoResults(string entity) =>
            $"No {entity} match your search";

        public string InvalidIds(string entity, IEnumerable<int> ids)
    => $"Invalid {entity} IDs: {string.Join(", ", ids)}";

        public string MissingRequiredAttributes(IEnumerable<string> names)
            => $"Missing required attributes: {string.Join(", ", names)}";

        public string InvalidEnum(string entity) =>
            $"Invalid {entity} type";
        public string InvalidEmail(string email) =>
            $"Invalid {email} format";
        public string PasswordLength(string password, int lenght) =>
            $"{password} must be at least {lenght} characters long";
        public string NoMatch(string password) =>
            $"{password} do not match";
        public string RegisteredEmail(string email) =>
            $"{email} is already registered";
        public string TenantMismatch() =>
            "You cannot modify an entity that belongs to another tenant";

        public string TenantMismatchConflict(string entity) =>
            $"This {entity} belongs to another client";
        #endregion
    }
}
