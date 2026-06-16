namespace Graduation.Domain.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string[] Errors { get; set; } = Array.Empty<string>();
    public string? Message { get; set; }

    public static ApiResponse<T> Ok(T data, string? message = null)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Data = data,
            Message = message
        };
    }

    public static ApiResponse<T> Failure(string[] errors, string? message = null)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Errors = errors,
            Message = message
        };
    }

    public static ApiResponse<T> Failure(string error, string? message = null)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Errors = new[] { error },
            Message = message
        };
    }
}

public class ApiResponse : ApiResponse<object>
{
    public static new ApiResponse Ok(object? data = null, string? message = null)
    {
        return new ApiResponse
        {
            Success = true,
            Data = data,
            Message = message
        };
    }

    public static new ApiResponse Failure(string[] errors, string? message = null)
    {
        return new ApiResponse
        {
            Success = false,
            Errors = errors,
            Message = message
        };
    }

    public static new ApiResponse Failure(string error, string? message = null)
    {
        return new ApiResponse
        {
            Success = false,
            Errors = new[] { error },
            Message = message
        };
    }
}
