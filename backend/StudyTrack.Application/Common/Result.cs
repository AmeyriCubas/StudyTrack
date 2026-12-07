namespace StudyTrack.Application.Common;

public enum ErrorType
{
    Validation = 0,
    Unauthorized = 1,
    NotFound = 2,
    Conflict = 3
}

/// <summary>
/// Represents the outcome of an application use case without using exceptions for expected business errors.
/// </summary>
public class Result
{
    protected Result(bool isSuccess, string? errorMessage, ErrorType? errorType)
    {
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
        ErrorType = errorType;
    }

    public bool IsSuccess { get; }
    public string? ErrorMessage { get; }
    public ErrorType? ErrorType { get; }

    public static Result Success() => new(true, null, null);

    public static Result Failure(string errorMessage, ErrorType errorType) =>
        new(false, errorMessage, errorType);
}

/// <summary>
/// Represents the outcome of an application use case that returns a value on success.
/// </summary>
public sealed class Result<T> : Result
{
    private Result(bool isSuccess, T? value, string? errorMessage, ErrorType? errorType)
        : base(isSuccess, errorMessage, errorType)
    {
        Value = value;
    }

    public T? Value { get; }

    public static Result<T> Success(T value) => new(true, value, null, null);

    public new static Result<T> Failure(string errorMessage, ErrorType errorType) =>
        new(false, default, errorMessage, errorType);
}
