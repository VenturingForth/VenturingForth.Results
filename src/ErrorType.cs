namespace VenturingForth.Results;

/// <summary>
/// Represents the type of an error, which indicates the category of the error.
/// </summary>
public enum ErrorType
{
    /// <summary>
    /// Represents a general failure that does not fit into any other category.
    /// </summary>
    Failure,

    /// <summary>
    /// Represents a validation error, which indicates that the input data is invalid or does not meet the required criteria.
    /// </summary>
    Validation,
    
    /// <summary>
    /// Represents a not found error, which indicates that the requested resource or entity could not be found.
    /// </summary>
    NotFound,
    
    /// <summary>
    /// Represents a conflict error, which indicates that there is a conflict with the current state of the resource or entity.
    /// </summary>
    Conflict,
    
    /// <summary>
    /// Represents an unauthorised error, which indicates that the user does not have the necessary permissions to access the resource or perform the operation.
    /// </summary>
    Unauthorised,
    
    /// <summary>
    /// Represents a forbidden error, which indicates that the user is not allowed to access the resource or perform the operation, even if they are authenticated.
    /// </summary>
    Forbidden,
    
    /// <summary>
    /// Represents an unexpected error, which indicates that an unexpected condition occurred that prevented the operation from completing successfully.
    /// </summary>
    Unexpected,
}