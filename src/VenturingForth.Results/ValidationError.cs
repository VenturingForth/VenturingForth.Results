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

    /// <summary>
    /// Determines whether the specified <see cref="ValidationError"/> is equal to the current <see cref="ValidationError"/>.
    /// Two <see cref="ValidationError"/> instances are considered equal if they have the same code, description and list of validation errors in the same order.
    /// </summary>
    /// <param name="other"></param>
    /// <returns></returns>
    public virtual bool Equals(ValidationError? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;

        return Code == other.Code
            && Description == other.Description
            && Errors.SequenceEqual(other.Errors);
    }

    /// <summary>
    /// Returns a hash code for the current <see cref="ValidationError"/> instance, which is based on the code, description and list of validation errors.
    /// </summary>
    /// <returns></returns>
    public override int GetHashCode() => HashCode.Combine(Code, Description, Errors);
}