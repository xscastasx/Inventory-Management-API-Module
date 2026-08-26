namespace InventoryManagement.API.Models
{
    /// <summary>
    /// Custom Error class
    /// </summary>
    public class Error
    {
        #region Properties
        public string Code { get; set; }
        public string Message { get; set; }
        public ErrorType Type { get; set; }
        #endregion

        #region Constructor
        private Error(string code, string message, ErrorType type)
        {
            Code = code;
            Message = message;
            Type = type;
        }
        #endregion

        #region Methods
        public static Error Validation(string code, string message)
        => new Error(code, message, ErrorType.Validation);

        public static Error NotFound(string code, string message)
            => new Error(code, message, ErrorType.NotFound);

        public static Error Conflict(string code, string message)
            => new Error(code, message, ErrorType.Conflict);

        public static Error BusinessRule(string code, string message)
            => new Error(code, message, ErrorType.BusinessRule);

        public static Error Unauthorized(string code, string message)
            => new Error(code, message, ErrorType.Unauthorized);
        #endregion
    }
}
