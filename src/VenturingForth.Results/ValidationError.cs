namespace VenturingForth.Results;

public record ValidationError : Error
{
    /// <summary>
    /// Gets the list of validation errors, which is a read-only list of <see cref="Error"/> objects 
    /// that represent the individual validation errors.
    /// </summary>
    public IReadOnlyList<Error> Errors { get; init; }
}