namespace InventoryManagement.API.Exceptions
{
    /// <summary>
    /// Implements a Bad Request Exception, mostly used in AttributeValueBuilder
    /// </summary>
    public class BadRequestException : Exception
    {
        #region Constructor
        public BadRequestException(string message) : base(message) { }
        #endregion
    }
}
