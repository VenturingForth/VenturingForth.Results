namespace VenturingForth.Results;

/// <summary>
/// Represents an error that can be returned from a method or operation.
/// The error must always contain an error type, code and a description, and 
/// may optionally contain metadata.
/// </summary>
public record Error
{
    /// <summary>
    /// Gets the error code, which is a string that uniquely identifies 
    /// the error.
    /// </summary>
    public string Code { get; init; }
    
    /// <summary>
    /// Gets the error description, which is a string that provides more information 
    /// about the error.
    /// </summary>
    public string Description { get; init; }
    
    /// <summary>
    /// Gets the error type, which indicates the category of the error.
    /// </summary>
    public ErrorType Type { get; init; }

    /// <summary>
    /// Gets the optional metadata associated with the error, which is a read-only dictionary
    /// that can contain additional information about the error.
    /// </summary>
    public IReadOnlyDictionary<string, object?>? Metadata { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Error"/> class with the specified code, description, type and optional metadata.
    /// </summary>
    /// <param name="code"></param>
    /// <param name="description"></param>
    /// <param name="type"></param>
    /// <param name="metadata"></param>
    public Error(string code, string description, ErrorType type, IReadOnlyDictionary<string, object?>? metadata = null)
    {
        Code = code;
        Description = description;
        Type = type;
        Metadata = metadata;
    }
}