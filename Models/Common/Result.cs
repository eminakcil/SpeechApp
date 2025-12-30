namespace SpeechApp.Models.Common;

public interface IServiceResult
{
    bool IsSuccess { get; }
    string? Error { get; }
    int StatusCode { get; }
    object? GetValue();
}

public class Result<T> : IServiceResult
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? Error { get; }
    public int StatusCode { get; }

    public object? GetValue() => Value;

    protected Result(bool isSuccess, T? value, string? error, int statusCode)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
        StatusCode = statusCode;
    }

    public static Result<T> Success(T value, int statusCode = 200) =>
        new(true, value, null, statusCode);

    public static Result<T> Failure(string error, int statusCode = 400) =>
        new(false, default, error, statusCode);
}
