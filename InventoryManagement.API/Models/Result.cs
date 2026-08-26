namespace InventoryManagement.API.Models
{
    /// <summary>
    /// Custom Result class
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class Result<T>
    {
        #region Properties
        public bool IsSuccess { get; set; }
        public T? Value { get; set; }
        public List<Error> Errors { get; set; } = new List<Error>();
        #endregion

        #region Constructor
        private Result(bool isSuccess, T? value, List<Error> errors)
        {
            IsSuccess = isSuccess;
            Value = value;
            Errors = errors;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Method for a Success Result.T
        /// </summary>
        /// <param name="value"></param>
        /// <returns>Result.T</returns>
        public static Result<T> Success(T value)
        => new Result<T>(true, value, default);


        /// <summary>
        /// Method for a Failure Result.T
        /// </summary>
        /// <param name="errors"></param>
        /// <returns>Result.T</returns>
        public static Result<T> Failure(List<Error> errors)
            => new Result<T>(false, default, errors);
        #endregion
    }
}
