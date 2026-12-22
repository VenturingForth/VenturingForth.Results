using VenturingForth.Results;

namespace VenturingForth.Results.UnitTests;

public class ErrorTests
{
    private const string Code = "User.NotFound";
    private const string Description = "No user with ID 42.";

    // Calls the factory method that matches the given ErrorType.
    private static Error Create(
        ErrorType type,
        string code = Code,
        string description = Description,
        IReadOnlyDictionary<string, object?>? metadata = null) =>
        type switch
        {
            ErrorType.Failure => Error.Failure(code, description, metadata),
            ErrorType.Validation => Error.Validation(code, description, metadata),
            ErrorType.NotFound => Error.NotFound(code, description, metadata),
            ErrorType.Conflict => Error.Conflict(code, description, metadata),
            ErrorType.Unauthorised => Error.Unauthorised(code, description, metadata),
            ErrorType.Forbidden => Error.Forbidden(code, description, metadata),
            ErrorType.Unexpected => Error.Unexpected(code, description, metadata),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null),
        };

    public static TheoryData<ErrorType> AllErrorTypes => new(Enum.GetValues<ErrorType>());

    // ---- Factory methods ----

    [Theory]
    [MemberData(nameof(AllErrorTypes))]
    public void Factory_SetsCodeDescriptionAndType(ErrorType type)
    {
        var error = Create(type);

        Assert.Equal(Code, error.Code);
        Assert.Equal(Description, error.Description);
        Assert.Equal(type, error.Type);
    }

    [Theory]
    [MemberData(nameof(AllErrorTypes))]
    public void Factory_WithoutMetadata_LeavesMetadataNull(ErrorType type)
    {
        var error = Create(type);

        Assert.Null(error.Metadata);
    }

    [Theory]
    [MemberData(nameof(AllErrorTypes))]
    public void Factory_WithMetadata_KeepsMetadata(ErrorType type)
    {
        var metadata = new Dictionary<string, object?> { ["userId"] = 42, ["note"] = null };

        var error = Create(type, metadata: metadata);

        Assert.NotNull(error.Metadata);
        Assert.Equal(42, error.Metadata["userId"]);
        Assert.Null(error.Metadata["note"]);
        Assert.Equal(2, error.Metadata.Count);
    }

    [Theory]
    [MemberData(nameof(AllErrorTypes))]
    public void Factory_ReturnsPlainError(ErrorType type)
    {
        var error = Create(type);

        Assert.Equal(typeof(Error), error.GetType());
    }

    [Fact]
    public void Validation_DoesNotReturnValidationError()
    {
        var error = Error.Validation(Code, Description);

        Assert.IsNotType<ValidationError>(error, exactMatch: false);
    }

    // ---- Equality ----

    [Fact]
    public void Errors_WithSameValues_AreEqual()
    {
        var first = Error.NotFound(Code, Description);
        var second = Error.NotFound(Code, Description);

        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.False(first != second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Errors_WithDifferentCode_AreNotEqual()
    {
        var first = Error.NotFound("User.NotFound", Description);
        var second = Error.NotFound("Order.NotFound", Description);

        Assert.NotEqual(first, second);
        Assert.True(first != second);
    }

    [Fact]
    public void Errors_WithDifferentDescription_AreNotEqual()
    {
        var first = Error.NotFound(Code, "No user with ID 42.");
        var second = Error.NotFound(Code, "No user with ID 43.");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Errors_WithDifferentType_AreNotEqual()
    {
        var first = Error.NotFound(Code, Description);
        var second = Error.Conflict(Code, Description);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_IgnoresMetadataContents()
    {
        var first = Error.NotFound(Code, Description, new Dictionary<string, object?> { ["userId"] = 42 });
        var second = Error.NotFound(Code, Description, new Dictionary<string, object?> { ["userId"] = 43 });

        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Equality_IgnoresMissingMetadata()
    {
        var withMetadata = Error.NotFound(Code, Description, new Dictionary<string, object?> { ["userId"] = 42 });
        var withoutMetadata = Error.NotFound(Code, Description);

        Assert.Equal(withMetadata, withoutMetadata);
        Assert.Equal(withoutMetadata, withMetadata);
        Assert.Equal(withMetadata.GetHashCode(), withoutMetadata.GetHashCode());
    }

    [Fact]
    public void Error_IsNotEqualToNull()
    {
        var error = Error.Failure(Code, Description);

        Assert.False(error.Equals(null));
        Assert.False(error == null);
        Assert.True(error != null);
    }

    // ---- Derived domain errors ----

    // A domain-defined error. This only compiles if Error is not sealed.
    private sealed record UserNotFoundError(int UserId)
        : Error("User.NotFound", $"No user with ID {UserId}.", ErrorType.NotFound);

    [Fact]
    public void DomainCode_CanDeriveItsOwnError()
    {
        Error error = new UserNotFoundError(42);

        Assert.Equal("User.NotFound", error.Code);
        Assert.Equal("No user with ID 42.", error.Description);
        Assert.Equal(ErrorType.NotFound, error.Type);
    }

    [Fact]
    public void DerivedError_IsNotEqualToPlainErrorWithSameValues()
    {
        Error derived = new UserNotFoundError(42);
        var plain = Error.NotFound("User.NotFound", "No user with ID 42.");

        Assert.NotEqual(plain, derived);
        Assert.NotEqual(derived, plain);
    }
}
