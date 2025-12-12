namespace Avaliacao.Siemens.API.Services;

public enum ServiceErrorType
{
    None,
    NotFound,
    Conflict,
    Validation
}

public class ServiceResult<T>
{
    public bool Success { get; init; }
    public T? Data { get; init; }
    public string Message { get; init; } = string.Empty;
    public ServiceErrorType ErrorType { get; init; } = ServiceErrorType.None;

    public static ServiceResult<T> Ok(T data, string message = "") =>
        new() { Success = true, Data = data, Message = message };

    public static ServiceResult<T> NotFound(string message) =>
        new() { Success = false, Message = message, ErrorType = ServiceErrorType.NotFound };

    public static ServiceResult<T> Conflict(string message) =>
        new() { Success = false, Message = message, ErrorType = ServiceErrorType.Conflict };

    public static ServiceResult<T> Validation(string message) =>
        new() { Success = false, Message = message, ErrorType = ServiceErrorType.Validation };
}
