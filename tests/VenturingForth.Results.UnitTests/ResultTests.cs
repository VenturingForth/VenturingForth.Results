using System.Reflection;

namespace VenturingForth.Results.UnitTests;

public class ResultTests
{
    private static Error NotFound() => Error.NotFound("User.NotFound", "No user with ID 42.");

    // ---- Factory methods ----

    [Fact]
    public void Success_IsASuccess()
    {
        Result result = Result.Success();

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
    }

    [Fact]
    public void Failure_IsAFailureWithTheGivenError()
    {
        var error = NotFound();

        Result result = Result.Failure(error);

        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Same(error, result.Error);
    }

    [Fact]
    public void Failure_KeepsADerivedError()
    {
        var error = new ValidationError("User.Invalid", "The user is not valid.", [NotFound()]);

        var result = Result.Failure(error);

        Assert.Same(error, result.Error);
    }

    [Fact]
    public void Failure_WithNullError_Throws()
    {
        Assert.ThrowsAny<ArgumentException>(() => Result.Failure(null!));
    }

    // ---- Error ----

    [Fact]
    public void Error_OnSuccess_Throws()
    {
        var result = Result.Success();

        Assert.Throws<InvalidOperationException>(() => result.Error);
    }

    // ---- Implicit conversion from Error ----

    [Fact]
    public void Error_ConvertsToAFailure()
    {
        var error = NotFound();

        Result result = error;

        Assert.True(result.IsFailure);
        Assert.Same(error, result.Error);
    }

    [Fact]
    public void DerivedError_ConvertsToAFailure()
    {
        var error = new ValidationError("User.Invalid", "The user is not valid.", [NotFound()]);

        Result result = error;

        Assert.True(result.IsFailure);
        Assert.Same(error, result.Error);
    }

    [Fact]
    public void NullError_DoesNotConvertToAFailure()
    {
        Error error = null!;

        Assert.ThrowsAny<ArgumentException>(() =>
        {
            Result result = error;
        });
    }

    // ---- TryGetError ----

    [Fact]
    public void TryGetError_OnFailure_ReturnsTrueAndTheError()
    {
        var error = NotFound();
        var result = Result.Failure(error);

        var found = result.TryGetError(out var actual);

        Assert.True(found);
        Assert.Same(error, actual);
    }

    [Fact]
    public void TryGetError_OnSuccess_ReturnsFalseAndNull()
    {
        var result = Result.Success();

        var found = result.TryGetError(out var actual);

        Assert.False(found);
        Assert.Null(actual);
    }

    // ---- Nullability ----

    // The build treats warnings as errors, so the tests in this section that read a member
    // without a null check only compile if the nullability attributes are correct.

    [Fact]
    public void Error_IsDeclaredNullable()
    {
        // Without this, the compiler gives no warning when a caller reads Error without a check.
        var property = typeof(Result).GetProperty(nameof(Result.Error))!;

        var nullability = new NullabilityInfoContext().Create(property);

        Assert.Equal(NullabilityState.Nullable, nullability.ReadState);
    }

    [Fact]
    public void Error_IsNotNull_WhenIsFailureIsTrue()
    {
        var result = Result.Failure(NotFound());

        var code = result.IsFailure ? result.Error.Code : null;

        Assert.Equal("User.NotFound", code);
    }

    [Fact]
    public void Error_IsNotNull_WhenIsSuccessIsFalse()
    {
        var result = Result.Failure(NotFound());

        var code = result.IsSuccess ? null : result.Error.Code;

        Assert.Equal("User.NotFound", code);
    }

    [Fact]
    public void TryGetError_ErrorIsNotNull_WhenItReturnsTrue()
    {
        var result = Result.Failure(NotFound());

        var code = result.TryGetError(out var error) ? error.Code : null;

        Assert.Equal("User.NotFound", code);
    }
}