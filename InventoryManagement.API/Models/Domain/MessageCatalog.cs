using InventoryManagement.API.Interfaces;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace InventoryManagement.API.Models.Domain
{
    public class MessageCatalog : IMessageCatalog
    {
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

        public string HasAssignedValues(string entity) =>
        $"{entity} cannot be deleted because it has assigned values.";

        public string NoEntityWithEntity(string entityA, string entityB) =>
        $"No {entityA} with that {entityB} found.";
        public string EntityWithEntityName(string entityA, string entityB) =>
        $"{entityA} name for this {entityB} already exists.";

        public string EntityWithNoEntity(string entityA, string entityB) =>
            $"{entityA} has no {entityB}.";

        public string EmptyString(string entity) =>
            $"{entity} cannot be empty";
        public string NoResults(string entity) =>
            $"No {entity} match your search";
    }
}
