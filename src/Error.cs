namespace VenturingForth.Results;

/// <summary>
/// Represents an error that can be returned from a method or operation.
/// The error must always contain an error type, code and a description, and 
/// may optionally contain metadata.
/// </summary>
public record Error
{
    public int Code { get; init; }
    public string Description { get; init; }
    public ErrorType Type { get; init; }
}