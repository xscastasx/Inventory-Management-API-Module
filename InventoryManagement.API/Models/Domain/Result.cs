namespace InventoryManagement.API.Models.Domain
{
    public class Result<T>
    {
        public bool IsSuccess { get; set; } //Var
        public T? Value { get; set; }
        public List<Error> Errors { get; set; } = new List<Error>();
        
        private Result(bool isSuccess, T? value, List<Error> errors)
        {
            IsSuccess = isSuccess;
            Value = value;
            Errors = errors;
        }

        public static Result<T> Success(T value)
        => new Result<T>(true, value, new List<Error>()); //Does it need the list?

        public static Result<T> Failure(List<Error> errors)
            => new Result<T>(false, default, errors);
    }
}
