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
    /// <param name="code">A stable, machine-readable code that identifies the error, for example <c>User.NotFound</c>.</param>
    /// <param name="description">A human-readable description of the error.</param>
    /// <param name="type">The category of the error.</param>
    /// <param name="metadata">Optional structured context for the error, for example IDs or field names. Equality ignores it.</param>
    public Error(string code, string description, ErrorType type, IReadOnlyDictionary<string, object?>? metadata = null)
    {
        Code = code;
        Description = description;
        Type = type;
        Metadata = metadata;
    }

    /// <summary>
    /// Creates a new instance of the <see cref="Error"/> class with the specified code, description and optional metadata, and sets the error type to <see cref="ErrorType.Failure"/>.
    /// </summary>
    /// <param name="code">A stable, machine-readable code that identifies the error, for example <c>User.NotFound</c>.</param>
    /// <param name="description">A human-readable description of the error.</param>
    /// <param name="metadata">Optional structured context for the error, for example IDs or field names. Equality ignores it.</param>
    /// <returns>A new <see cref="Error"/> with the <see cref="ErrorType.Failure"/> type.</returns>
    public static Error Failure(string code, string description, IReadOnlyDictionary<string, object?>? metadata = null) =>
        new(code, description, ErrorType.Failure, metadata);

    /// <summary>
    /// Creates a new instance of the <see cref="Error"/> class with the specified code, description and optional metadata, and sets the error type to <see cref="ErrorType.Validation"/>.
    /// </summary>
    /// <param name="code">A stable, machine-readable code that identifies the error, for example <c>User.NotFound</c>.</param>
    /// <param name="description">A human-readable description of the error.</param>
    /// <param name="metadata">Optional structured context for the error, for example IDs or field names. Equality ignores it.</param>
    /// <returns>A new <see cref="Error"/> with the <see cref="ErrorType.Validation"/> type.</returns>
    public static Error Validation(string code, string description, IReadOnlyDictionary<string, object?>? metadata = null) =>
        new(code, description, ErrorType.Validation, metadata);

    /// <summary>
    /// Creates a new instance of the <see cref="Error"/> class with the specified code, description and optional metadata, and sets the error type to <see cref="ErrorType.NotFound"/>.
    /// </summary>
    /// <param name="code">A stable, machine-readable code that identifies the error, for example <c>User.NotFound</c>.</param>
    /// <param name="description">A human-readable description of the error.</param>
    /// <param name="metadata">Optional structured context for the error, for example IDs or field names. Equality ignores it.</param>
    /// <returns>A new <see cref="Error"/> with the <see cref="ErrorType.NotFound"/> type.</returns>
    public static Error NotFound(string code, string description, IReadOnlyDictionary<string, object?>? metadata = null) =>
        new(code, description, ErrorType.NotFound, metadata);

    /// <summary>
    /// Creates a new instance of the <see cref="Error"/> class with the specified code, description and optional metadata, and sets the error type to <see cref="ErrorType.Conflict"/>.
    /// </summary>
    /// <param name="code">A stable, machine-readable code that identifies the error, for example <c>User.NotFound</c>.</param>
    /// <param name="description">A human-readable description of the error.</param>
    /// <param name="metadata">Optional structured context for the error, for example IDs or field names. Equality ignores it.</param>
    /// <returns>A new <see cref="Error"/> with the <see cref="ErrorType.Conflict"/> type.</returns>
    public static Error Conflict(string code, string description, IReadOnlyDictionary<string, object?>? metadata = null) =>
        new(code, description, ErrorType.Conflict, metadata);

    /// <summary>
    /// Creates a new instance of the <see cref="Error"/> class with the specified code, description and optional metadata, and sets the error type to <see cref="ErrorType.Unauthorised"/>.
    /// </summary>
    /// <param name="code">A stable, machine-readable code that identifies the error, for example <c>User.NotFound</c>.</param>
    /// <param name="description">A human-readable description of the error.</param>
    /// <param name="metadata">Optional structured context for the error, for example IDs or field names. Equality ignores it.</param>
    /// <returns>A new <see cref="Error"/> with the <see cref="ErrorType.Unauthorised"/> type.</returns>
    public static Error Unauthorised(string code, string description, IReadOnlyDictionary<string, object?>? metadata = null) =>
        new(code, description, ErrorType.Unauthorised, metadata);

    /// <summary>
    /// Creates a new instance of the <see cref="Error"/> class with the specified code, description and optional metadata, and sets the error type to <see cref="ErrorType.Forbidden"/>.
    /// </summary>
    /// <param name="code">A stable, machine-readable code that identifies the error, for example <c>User.NotFound</c>.</param>
    /// <param name="description">A human-readable description of the error.</param>
    /// <param name="metadata">Optional structured context for the error, for example IDs or field names. Equality ignores it.</param>
    /// <returns>A new <see cref="Error"/> with the <see cref="ErrorType.Forbidden"/> type.</returns>
    public static Error Forbidden(string code, string description, IReadOnlyDictionary<string, object?>? metadata = null) =>
        new(code, description, ErrorType.Forbidden, metadata);

    /// <summary>
    /// Creates a new instance of the <see cref="Error"/> class with the specified code, description and optional metadata, and sets the error type to <see cref="ErrorType.Unexpected"/>.
    /// </summary>
    /// <param name="code">A stable, machine-readable code that identifies the error, for example <c>User.NotFound</c>.</param>
    /// <param name="description">A human-readable description of the error.</param>
    /// <param name="metadata">Optional structured context for the error, for example IDs or field names. Equality ignores it.</param>
    /// <returns>A new <see cref="Error"/> with the <see cref="ErrorType.Unexpected"/> type.</returns>
    public static Error Unexpected(string code, string description, IReadOnlyDictionary<string, object?>? metadata = null) =>
        new(code, description, ErrorType.Unexpected, metadata);

    /// <summary>
    /// Determines whether the specified <see cref="Error"/> is equal to the current <see cref="Error"/>.
    /// Two errors are equal if they have the same runtime type, <see cref="Code"/>, <see cref="Description"/> and <see cref="Type"/>.
    /// Equality ignores <see cref="Metadata"/>.
    /// </summary>
    /// <param name="other">The error to compare with the current error.</param>
    /// <returns><c>true</c> if the two errors are equal; otherwise, <c>false</c>.</returns>
    public virtual bool Equals(Error? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;

        return EqualityContract == other.EqualityContract
            && Code == other.Code
            && Description == other.Description
            && Type == other.Type;
    }

    /// <summary>
    /// Returns a hash code for the current <see cref="Error"/>, based on the same values as <see cref="Equals(Error)"/>.
    /// </summary>
    /// <returns>A hash code for the current error.</returns>
    public override int GetHashCode() => HashCode.Combine(EqualityContract, Code, Description, Type);
}