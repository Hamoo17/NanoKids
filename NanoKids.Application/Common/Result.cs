namespace NanoKids.Application.Common.Models;

/// <summary>
/// Consistent API response wrapper for all endpoints.
/// Provides standardized success/error handling for Swagger documentation.
/// </summary>
public record Result<T>
{
    public bool Success { get; init; }
    public T? Data { get; init; }
    public string? Error { get; init; }
    public List<string>? ValidationErrors { get; init; }

    private Result(bool success, T? data, string? error, List<string>? validationErrors)
    {
        Success = success;
        Data = data;
        Error = error;
        ValidationErrors = validationErrors;
    }

    public static Result<T> Ok(T data) => new(true, data, null, null);
    
    public static Result<T> Fail(string error) => new(false, default, error, null);
    
    public static Result<T> FailValidation(List<string> errors) => new(false, default, "Validation failed", errors);
    
    public static Result<T> FailValidation(string error) => new(false, default, "Validation failed", [error]);
}

/// <summary>
/// Non-generic result for operations that don't return data.
/// </summary>
public record Result
{
    public bool Success { get; init; }
    public string? Error { get; init; }
    public List<string>? ValidationErrors { get; init; }

    private Result(bool success, string? error, List<string>? validationErrors)
    {
        Success = success;
        Error = error;
        ValidationErrors = validationErrors;
    }

    public static Result Ok() => new(true, null, null);
    
    public static Result Fail(string error) => new(false, error, null);
    
    public static Result FailValidation(List<string> errors) => new(false, "Validation failed", errors);
}
