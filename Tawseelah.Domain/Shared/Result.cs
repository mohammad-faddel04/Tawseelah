namespace Tawseelah.Domain.Shared;

public enum ResultErrorType
{
    None,
    Validation,
    NotFound,
    Conflict,
    Unauthorized,
    Forbidden
}

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public string Error { get; }
    public ResultErrorType ErrorType { get; }

    protected Result(bool isSuccess, string error, ResultErrorType errorType)
    {
        if (isSuccess && !string.IsNullOrWhiteSpace(error))
            throw new InvalidOperationException("A success result cannot have an error message.");

        if (!isSuccess && string.IsNullOrWhiteSpace(error))
            throw new InvalidOperationException("A failure result must have an error message.");

        if (isSuccess && errorType != ResultErrorType.None)
            throw new InvalidOperationException("A success result cannot have an error type.");

        if (!isSuccess && errorType == ResultErrorType.None)
            throw new InvalidOperationException("A failure result must have an error type.");

        IsSuccess = isSuccess;
        Error = error;
        ErrorType = errorType;
    }

    public static Result Success() => new(true, string.Empty, ResultErrorType.None);
    public static Result Failure(
        string error,
        ResultErrorType errorType = ResultErrorType.Validation) =>
        new(false, error, errorType);

    public static Result<T> Success<T>(T value) =>
        new(value, true, string.Empty, ResultErrorType.None);

    public static Result<T> Failure<T>(
        string error,
        ResultErrorType errorType = ResultErrorType.Validation) =>
        new(default, false, error, errorType);
}

public class Result<T> : Result
{
    private readonly T? _value;

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("The value of a failure result cannot be accessed.");

    protected internal Result(
        T? value,
        bool isSuccess,
        string error,
        ResultErrorType errorType)
        : base(isSuccess, error, errorType)
    {
        _value = value;
    }
}
