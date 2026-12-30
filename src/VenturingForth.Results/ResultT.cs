namespace VenturingForth.Results;

/// <summary>
/// Represents the result of an operation, which can either be a success or a failure.
/// </summary>
/// <typeparam name="T">The type of the value returned by the operation.</typeparam>
public class Result<T> : Result
{
    /// <summary>
    /// Gets the value returned by the operation, if any. If the result is a failure, an InvalidOperationException will be thrown.
    /// </summary>
    public T? Value { get; }

    /// <summary>
    /// Attempts to get the value returned by the operation.
    /// </summary>
    /// <param name="value">When this method returns, contains the value returned by the operation, if any.</param>
    /// <returns><c>true</c> if the value was retrieved successfully; otherwise, <c>false</c>.</returns>
    public bool TryGetValue(out T? value)
    {
        value = Value;
        return IsSuccess;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Result{T}"/> class with the optional value.
    /// </summary>
    /// <param name="value">The value returned by the operation, if any.</param>
    internal Result(T value) : base()
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Result{T}"/> class with the specified error.
    /// </summary>
    /// <param name="error">The error associated with the result.</param>
    internal Result(Error error) : base(error)
    {
        throw new NotImplementedException();
    }
}