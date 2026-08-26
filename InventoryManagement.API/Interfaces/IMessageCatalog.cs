namespace InventoryManagement.API.Interfaces
{
    public interface IMessageCatalog
    {
        string EntityNotExists(string entity);
        string EntityNameExists(string entity);
        string NotFound(string entity);
        string SystemCannotDelete(string entity);
        string SystemCannotChange(string entity);
        string HasAssignedValues(string entityA, string entityB);
        string NoEntityWithEntity(string entityA, string entityB);
        string EntityWithEntityName(string entityA, string entityB);
        string EntityWithNoEntity(string entityA, string entityB);
        string EmptyString(string entity);
        string EmptyId(string entity);
        string NoResults(string entity);

        string InvalidIds(string entity, IEnumerable<int> ids);
        string MissingRequiredAttributes(IEnumerable<string> names);
        string InvalidEnum(string entity);
        string InvalidEmail(string email);
        string PasswordLength(string password, int lenght);
        string NoMatch(string password);
        string RegisteredEmail(string email);
        string TenantMismatch();
        string TenantMismatchConflict(string entity);
    }
}

