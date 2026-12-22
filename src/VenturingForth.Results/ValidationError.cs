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
    /// <param name="code">A stable, machine-readable code that identifies the error, for example <c>User.NotFound</c>.</param>
    /// <param name="description">A human-readable description of the error.</param>
    /// <param name="errors">The individual errors, in order.</param>
    public ValidationError(string code, string description, IReadOnlyList<Error> errors) : base(code, description, ErrorType.Validation)
    {
        Errors = errors;
    }

    /// <summary>
    /// Determines whether the specified <see cref="ValidationError"/> is equal to the current <see cref="ValidationError"/>.
    /// Two <see cref="ValidationError"/> instances are equal if they have the same runtime type, code and description, and their <see cref="Errors"/> lists hold equal errors in the same order.
    /// </summary>
    /// <param name="other">The validation error to compare with the current validation error.</param>
    /// <returns><c>true</c> if the two validation errors are equal; otherwise, <c>false</c>.</returns>
    public virtual bool Equals(ValidationError? other)
    {
        return base.Equals(other)
            && Errors.SequenceEqual(other!.Errors);
    }

    /// <summary>
    /// Returns a hash code for the current <see cref="ValidationError"/>, based on the same values as <see cref="Equals(ValidationError)"/>.
    /// </summary>
    /// <returns>A hash code for the current validation error.</returns>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(base.GetHashCode());
        foreach (var error in Errors)
        {
            hash.Add(error);
        }
        return hash.ToHashCode();
    }
}