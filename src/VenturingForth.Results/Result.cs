using System.Diagnostics.CodeAnalysis;

namespace VenturingForth.Results;

/// <summary>
/// Represents the result of an operation, which can either be a success or a failure.
/// </summary>
public class Result
{
    private readonly Error? _error;

    /// <summary>
    /// Returns true if the result is a success, false otherwise.
    /// </summary>
    [MemberNotNullWhen(false, nameof(Error))]
    public virtual bool IsSuccess { get; }

    /// <summary>
    /// Returns true if the result is a failure, false otherwise.
    /// </summary>
    [MemberNotNullWhen(true, nameof(Error))]
    public virtual bool IsFailure => !IsSuccess;

    /// <summary>
    /// Gets the error associated with the result, if any. If the result is a success, an InvalidOperationException will be thrown.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is a success.</exception>
    public Error? Error => _error ?? throw new InvalidOperationException("Cannot access Error when the result is a success.");

    /// <summary>
    /// Attempts to get the error associated with the result.
    /// </summary>
    /// <param name="error">When this method returns, contains the error associated with the result, if any.</param>
    /// <returns>true if the result is a failure and an error is available; otherwise, false.</returns>
    public bool TryGetError([NotNullWhen(true)] out Error? error)
    {
        error = _error;
        return error is not null;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Result"/> class with the optional error.
    /// </summary>
    /// <param name="error">The error associated with the result, if any.</param>
    private protected Result(Error? error = null)
    {
        IsSuccess = error is null;
        _error = error;
    }

    /// <summary>
    /// Creates a new instance of the <see cref="Result"/> class representing a successful operation.
    /// </summary>
    /// <returns>The successful result.</returns>
    public static Result Success() => new Result();

    /// <summary>
    /// Creates a new instance of the <see cref="Result"/> class representing a failed operation.
    /// </summary>
    /// <param name="error">The error associated with the failure.</param>
    /// <returns>The failed result.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="error"/> is null.</exception>
    public static Result Failure(Error error)
    {
        if (error is null)
        {
            throw new ArgumentNullException(nameof(error));
        }

        return new Result(error);
    }

    /// <summary>
    /// Creates a new instance of the <see cref="Result{T}"/> class representing a successful operation with the specified value.
    /// </summary>
    /// <typeparam name="T">The type of the value returned by the operation.</typeparam>
    /// <param name="value">The value returned by the operation.</param>
    /// <returns>The successful result.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is null.</exception>
    public static Result<T> Success<T>(T value)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        return new Result<T>(value);
    }

    /// <summary>
    /// Creates a new instance of the <see cref="Result{T}"/> class representing a failed operation with the specified error.
    /// </summary>
    /// <typeparam name="T">The type of the value returned by the operation.</typeparam>
    /// <param name="error">The error associated with the failure.</param>
    /// <returns>The failed result.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="error"/> is null.</exception>
    public static Result<T> Failure<T>(Error error)
    {
        if (error is null)
        {
            throw new ArgumentNullException(nameof(error));
        }

        return new Result<T>(error);
    }

    /// <summary>
    /// Converts this <see cref="Error"/> instance to a <see cref="Result"/> instance.
    /// </summary>
    /// <param name="error">The error to convert.</param>
    /// <returns>The failed result.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="error"/> is null.</exception>
    public static implicit operator Result(Error error) => Failure(error);
}