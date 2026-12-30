namespace VenturingForth.Results;

/// <summary>
/// Represents the result of an operation, which can either be a success or a failure.
/// </summary>
public class Result
{
    /// <summary>
    /// Returns true if the result is a success, false otherwise.
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// Returns true if the result is a failure, false otherwise.
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// Gets the error associated with the result, if any. If the result is a success, an InvalidOperationException will be thrown.
    /// </summary>
    public Error? Error { get; }

    /// <summary>
    /// Attempts to get the error associated with the result.
    /// </summary>
    /// <param name="error">When this method returns, contains the error associated with the result, if any.</param>
    /// <returns>true if the result is a failure and an error is available; otherwise, false.</returns>
    public bool TryGetError(out Error? error)
    {
        error = Error;
        return Error is not null;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Result"/> class with the specified success status and optional error.
    /// </summary>
    /// <param name="error">The error associated with the result, if any.</param>
    private protected Result(Error? error = null)
    {
        throw new NotImplementedException();
    }
}