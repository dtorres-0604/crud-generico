namespace CrudGenerico.Api.Application.Common;

public class OperationResult
{
    public bool Succeeded { get; init; }

    public string Message { get; init; } = string.Empty;

    public string? ErrorCode { get; init; }

    public static OperationResult Success(string message = "Operacion completada.")
    {
        return new OperationResult
        {
            Succeeded = true,
            Message = message,
        };
    }

    public static OperationResult Failure(string message, string? errorCode = null)
    {
        return new OperationResult
        {
            Succeeded = false,
            Message = message,
            ErrorCode = errorCode,
        };
    }
}

public class OperationResult<T> : OperationResult
{
    public T? Data { get; init; }

    public static OperationResult<T> Success(T data, string message = "Operacion completada.")
    {
        return new OperationResult<T>
        {
            Succeeded = true,
            Message = message,
            Data = data,
        };
    }

    public new static OperationResult<T> Failure(string message, string? errorCode = null)
    {
        return new OperationResult<T>
        {
            Succeeded = false,
            Message = message,
            ErrorCode = errorCode,
            Data = default,
        };
    }
}
