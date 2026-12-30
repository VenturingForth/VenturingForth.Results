using System.Diagnostics.CodeAnalysis;

namespace VenturingForth.Results;

/// <summary>
/// Represents the result of an operation, which can either be a success or a failure.
/// </summary>
/// <typeparam name="T">The type of the value returned by the operation.</typeparam>
public class Result<T> : Result
{
    private readonly T? _value;
    
    /// <summary>
    /// Gets a value indicating whether the operation was successful.
    /// </summary>
    [MemberNotNullWhen(true, nameof(Value))]
    public override bool IsSuccess => base.IsSuccess;

    /// <summary>
    /// Gets a value indicating whether the operation failed.
    /// </summary>
    [MemberNotNullWhen(false, nameof(Value))]
    public override bool IsFailure => base.IsFailure;

    /// <summary>
    /// Gets the value returned by the operation, if any. If the result is a failure, an InvalidOperationException will be thrown.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is a failure.</exception>
    public T? Value => IsSuccess ? _value : throw new InvalidOperationException("Cannot access Value when the result is a failure.");

    /// <summary>
    /// Attempts to get the value returned by the operation.
    /// </summary>
    /// <param name="value">When this method returns, contains the value returned by the operation, if any.</param>
    /// <returns><c>true</c> if the value was retrieved successfully; otherwise, <c>false</c>.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T value)
    {
        value = _value;
        return IsSuccess;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Result{T}"/> class with the specified value.
    /// </summary>
    /// <param name="value">The value returned by the operation.</param>
    internal Result(T value) : base()
    {
        _value = value;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Result{T}"/> class with the specified error.
    /// </summary>
    /// <param name="error">The error associated with the result.</param>
    internal Result(Error error) : base(error){}

    /// <summary>
    /// Converts the specified value to a successful <see cref="Result{T}"/> instance.
    /// </summary>
    /// <param name="value">The value to convert.</param>
    /// <returns>The successful result.</returns>
    /// <remarks>
    /// This conversion is not available when <typeparamref name="T"/> is an interface type or <see cref="Error"/>.
    /// Use <see cref="Result.Success{T}(T)"/> instead.
    /// </remarks>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is null.</exception>
    public static implicit operator Result<T>(T value) => Success(value);

    /// <summary>
    /// Converts the specified error to a failed <see cref="Result{T}"/> instance.
    /// </summary>
    /// <param name="error">The error to convert.</param>
    /// <returns>The failed result.</returns>
    /// <remarks>
    /// This conversion is not available when <typeparamref name="T"/> is <see cref="Error"/>.
    /// Use <see cref="Result.Failure{T}(Error)"/> instead.
    /// </remarks>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="error"/> is null.</exception>
    public static implicit operator Result<T>(Error error) => Failure<T>(error);
}