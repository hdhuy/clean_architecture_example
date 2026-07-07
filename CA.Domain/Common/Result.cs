namespace CA.Domain.Common;

/// <summary>
/// Result pattern primitive used for expected business outcomes.
/// </summary>
public class Result
{
    protected Result(bool isSuccess, IReadOnlyCollection<Error> errors)
    {
        IsSuccess = isSuccess;
        Errors = errors;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public IReadOnlyCollection<Error> Errors { get; }

    public static Result Success() => new(true, Array.Empty<Error>());

    public static Result Failure(params Error[] errors) => new(false, errors);
}

/// <summary>
/// Result pattern primitive that carries a value on success.
/// </summary>
public sealed class Result<TValue> : Result
{
    private readonly TValue? _value;

    private Result(TValue value)
        : base(true, Array.Empty<Error>())
    {
        _value = value;
    }

    private Result(IReadOnlyCollection<Error> errors)
        : base(false, errors)
    {
    }

    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Cannot access the value of a failed result.");

    public static Result<TValue> Success(TValue value) => new(value);

    public static new Result<TValue> Failure(params Error[] errors) => new(errors);
}
