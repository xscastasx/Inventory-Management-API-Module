namespace InventoryManagement.API.Models
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public T? Data { get; set; }
        public List<string>? Errors { get; set; }

        // Success response
        public static ApiResponse<T> Ok(T data) =>
            new ApiResponse<T>
            {
                Success = true,
                Data = data,
                Errors = null
            };

        // Failure: accepts multiple string arguments
        public static ApiResponse<T> Fail(params string[] errors) =>
            new ApiResponse<T>
            {
                Success = false,
                Errors = errors.ToList(),
                Data = default
            };

        // Failure: accepts a List<string> (for validators)
        public static ApiResponse<T> Fail(List<string> errors) =>
            new ApiResponse<T>
            {
                Success = false,
                Errors = errors,
                Data = default
            };
    }
}
