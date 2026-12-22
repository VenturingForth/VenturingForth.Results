namespace VenturingForth.Results;

/// <summary>
/// Represents a validation error, which indicates that the input data is invalid or does not meet the required criteria.
/// </summary>
public record ValidationError : Error
{
    /// <summary>
    /// Gets the list of validation errors, which is a read-only list of <see cref="Error"/> objects 
    /// that represent the individual validation errors.
    /// </summary>
    public IReadOnlyList<Error> Errors { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationError"/> class with the specified code, description and list of validation errors.
    /// </summary>
    /// <param name="code"></param>
    /// <param name="description"></param>
    /// <param name="errors"></param>
    public ValidationError(string code, string description, IReadOnlyList<Error> errors)        : base(code, description, ErrorType.Validation)
    {
        Errors = errors;
    }
}