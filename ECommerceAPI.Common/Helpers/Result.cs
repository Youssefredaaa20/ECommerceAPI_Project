namespace ECommerceAPI.Common.Helpers
{
    public class Result<T>
    {
        public bool IsSuccess { get; set; }
        public T? Data { get; set; }
        public string? Message { get; set; }
        public int StatusCode { get; set; }
        public List<string>? Errors { get; set; }

        public static Result<T> Success(T data, string message = "Success", int statusCode = 200)
        {
            return new Result<T>
            {
                IsSuccess = true,
                Data = data,
                Message = message,
                StatusCode = statusCode
            };
        }

        public static Result<T> Created(T data, string message = "Created successfully")
        {
            return new Result<T>
            {
                IsSuccess = true,
                Data = data,
                Message = message,
                StatusCode = 201
            };
        }

        public static Result<T> Failure(string message, int statusCode = 400, List<string>? errors = null)
        {
            return new Result<T>
            {
                IsSuccess = false,
                Message = message,
                StatusCode = statusCode,
                Errors = errors
            };
        }

        public static Result<T> NotFound(string message = "Resource not found")
        {
            return new Result<T>
            {
                IsSuccess = false,
                Message = message,
                StatusCode = 404
            };
        }

        public static Result<T> Unauthorized(string message = "Unauthorized")
        {
            return new Result<T>
            {
                IsSuccess = false,
                Message = message,
                StatusCode = 401
            };
        }
    }
}
