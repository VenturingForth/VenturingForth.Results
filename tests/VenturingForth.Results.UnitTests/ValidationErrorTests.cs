namespace VenturingForth.Results.UnitTests;

public class ValidationErrorTests
{
    private const string Code = "User.Invalid";
    private const string Description = "The user is not valid.";

    private static Error NameRequired() => Error.Validation("User.NameRequired", "Name is required.");

    private static Error EmailInvalid() => Error.Validation("User.EmailInvalid", "Email is not valid.");

    // ---- Construction ----

    [Fact]
    public void Constructor_SetsCodeDescriptionAndErrors()
    {
        Error[] errors = [NameRequired(), EmailInvalid()];

        var error = new ValidationError(Code, Description, errors);

        Assert.Equal(Code, error.Code);
        Assert.Equal(Description, error.Description);
        Assert.Equal(errors, error.Errors);
    }

    [Fact]
    public void Type_IsAlwaysValidation()
    {
        var error = new ValidationError(Code, Description, [NameRequired()]);

        Assert.Equal(ErrorType.Validation, error.Type);
    }

    [Fact]
    public void ValidationError_IsAnError()
    {
        Error error = new ValidationError(Code, Description, [NameRequired()]);

        Assert.IsType<ValidationError>(error);
    }

    // ---- Equality ----

    [Fact]
    public void ValidationErrors_WithSameErrorsInSameOrder_AreEqual()
    {
        // Separate list instances, so that only a content comparison can pass.
        var first = new ValidationError(Code, Description, new List<Error> { NameRequired(), EmailInvalid() });
        var second = new ValidationError(Code, Description, new List<Error> { NameRequired(), EmailInvalid() });

        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void ValidationErrors_WithSameErrorsInDifferentOrder_AreNotEqual()
    {
        var first = new ValidationError(Code, Description, [NameRequired(), EmailInvalid()]);
        var second = new ValidationError(Code, Description, [EmailInvalid(), NameRequired()]);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void ValidationErrors_WithDifferentErrors_AreNotEqual()
    {
        var first = new ValidationError(Code, Description, [NameRequired()]);
        var second = new ValidationError(Code, Description, [EmailInvalid()]);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void ValidationErrors_WithDifferentErrorCount_AreNotEqual()
    {
        var first = new ValidationError(Code, Description, [NameRequired()]);
        var second = new ValidationError(Code, Description, [NameRequired(), EmailInvalid()]);

        Assert.NotEqual(first, second);
        Assert.NotEqual(second, first);
    }

    [Fact]
    public void ValidationErrors_WithNoErrors_AreEqual()
    {
        var first = new ValidationError(Code, Description, []);
        var second = new ValidationError(Code, Description, new List<Error>());

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void ValidationErrors_WithDifferentCode_AreNotEqual()
    {
        var first = new ValidationError("User.Invalid", Description, [NameRequired()]);
        var second = new ValidationError("Order.Invalid", Description, [NameRequired()]);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void ValidationErrors_WithDifferentDescription_AreNotEqual()
    {
        var first = new ValidationError(Code, "The user is not valid.", [NameRequired()]);
        var second = new ValidationError(Code, "The order is not valid.", [NameRequired()]);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void ListComparison_UsesErrorEquality_SoInnerMetadataIsIgnored()
    {
        var first = new ValidationError(Code, Description,
            [Error.Validation("User.NameRequired", "Name is required.", new Dictionary<string, object?> { ["field"] = "Name" })]);
        var second = new ValidationError(Code, Description,
            [Error.Validation("User.NameRequired", "Name is required.")]);

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void ValidationError_IsNotEqualToPlainErrorWithSameValues()
    {
        Error validationError = new ValidationError(Code, Description, []);
        var plain = Error.Validation(Code, Description);

        Assert.NotEqual(plain, validationError);
        Assert.NotEqual(validationError, plain);
    }
}
