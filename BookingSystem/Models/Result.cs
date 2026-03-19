namespace BookingSystem.Models
{
    public class Result<T>
    {
        public bool Success { get; private set; }

        public string? ErrorMessage { get; private set; }

        public T Value { get; private set; } = default!;

        public int StatusCode { get; private set; }

        public static Result<T> Ok(T data, int statusCode = 200) => new()
        {
            Success = true,
            Value = data,
            StatusCode = statusCode
        };

        public static Result<T> Failed(string error, int statusCode = 400) => new()
        {
            Success = false,
            ErrorMessage = error,
            StatusCode = statusCode
        };

        public static Result<T> NotFound(string errorMessage = "Resource not found.") => new Result<T>
        {
            Success = false,
            ErrorMessage = errorMessage,
            StatusCode = 404
        };

        public static Result<T> InternalServerError(string errorMessage = "An internal server error occurred.") => new Result<T>
        {
            Success = false,
            ErrorMessage = errorMessage,
            StatusCode = 500
        };

        public static Result<T> Unauthorized(string errorMessage = "Unauthorized.") => new Result<T>
        {
            Success = false,
            ErrorMessage = errorMessage,
            StatusCode = 401
        };

        public static Result<T> Forbidden(string errorMessage = "Forbidden.") => new Result<T>
        {
            Success = false,
            ErrorMessage = errorMessage,
            StatusCode = 403
        };

        public static Result<T> FromError<U>(Result<U> result)
        {
            return new Result<T>
            {
                Success = false,
                ErrorMessage = result.ErrorMessage,
                StatusCode = result.StatusCode
            };
        }
    }
}
