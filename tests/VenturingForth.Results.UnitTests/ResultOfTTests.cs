using System.Reflection;

namespace VenturingForth.Results.UnitTests;

public class ResultOfTTests
{
    private static Error NotFound() => Error.NotFound("User.NotFound", "No user with ID 42.");

    // ---- Factory methods ----

    [Fact]
    public void Success_IsASuccessWithTheGivenValue()
    {
        Result<int> result = Result.Success(42);

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void Success_KeepsTheSameReference()
    {
        var value = new List<int> { 1, 2 };

        var result = Result.Success(value);

        Assert.Same(value, result.Value);
    }

    [Fact]
    public void Success_WithDefaultOfAValueType_IsStillASuccess()
    {
        var result = Result.Success(0);

        Assert.True(result.IsSuccess);
        Assert.Equal(0, result.Value);
    }

    [Fact]
    public void Success_WithNullValue_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => Result.Success<string>(null!));
    }

    [Fact]
    public void Success_WithNullValueOfANullableType_Throws()
    {
        // A success always has a value, even when T allows null.
        Assert.Throws<ArgumentNullException>(() => Result.Success<string?>(null));
        Assert.Throws<ArgumentNullException>(() => Result.Success<int?>(null));
    }

    [Fact]
    public void Failure_IsAFailureWithTheGivenError()
    {
        var error = NotFound();

        Result<int> result = Result.Failure<int>(error);

        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Same(error, result.Error);
    }

    [Fact]
    public void Failure_WithNullError_Throws()
    {
        Assert.ThrowsAny<ArgumentException>(() => Result.Failure<int>(null!));
    }

    // ---- Value and Error ----

    [Fact]
    public void Value_OnFailure_Throws()
    {
        var valueType = Result.Failure<int>(NotFound());
        var referenceType = Result.Failure<string>(NotFound());

        Assert.Throws<InvalidOperationException>(() => valueType.Value);
        Assert.Throws<InvalidOperationException>(() => referenceType.Value);
    }

    [Fact]
    public void Error_OnSuccess_Throws()
    {
        var result = Result.Success(42);

        Assert.Throws<InvalidOperationException>(() => result.Error);
    }

    // ---- Inheritance ----

    [Fact]
    public void Success_BehavesTheSameThroughTheBaseType()
    {
        Result result = Result.Success(42);

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Throws<InvalidOperationException>(() => result.Error);
        Assert.False(result.TryGetError(out _));
    }

    [Fact]
    public void Failure_BehavesTheSameThroughTheBaseType()
    {
        var error = NotFound();

        Result result = Result.Failure<int>(error);

        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Same(error, result.Error);
        Assert.True(result.TryGetError(out var actual));
        Assert.Same(error, actual);
    }

    // ---- Implicit conversions ----

    [Fact]
    public void Value_ConvertsToASuccess()
    {
        Result<string> result = "Josh";

        Assert.True(result.IsSuccess);
        Assert.Equal("Josh", result.Value);
    }

    [Fact]
    public void NullValue_DoesNotConvertToASuccess()
    {
        string value = null!;

        Assert.Throws<ArgumentNullException>(() =>
        {
            Result<string> result = value;
        });
    }

    [Fact]
    public void Error_ConvertsToAFailure()
    {
        var error = NotFound();

        Result<string> result = error;

        Assert.True(result.IsFailure);
        Assert.Same(error, result.Error);
    }

    [Fact]
    public void DerivedError_ConvertsToAFailure()
    {
        var error = new ValidationError("User.Invalid", "The user is not valid.", [NotFound()]);

        Result<string> result = error;

        Assert.True(result.IsFailure);
        Assert.Same(error, result.Error);
    }

    [Fact]
    public void NullError_DoesNotConvertToAFailure()
    {
        Error error = null!;

        Assert.ThrowsAny<ArgumentException>(() =>
        {
            Result<int> result = error;
        });
    }

    [Fact]
    public void InterfaceValue_UsesTheFactoryMethod()
    {
        // C# does not allow an implicit conversion from an interface type,
        // so "Result<IReadOnlyList<int>> result = value;" does not compile.
        IReadOnlyList<int> value = [1, 2];

        Result<IReadOnlyList<int>> result = Result.Success(value);

        Assert.Same(value, result.Value);
    }

    // ---- TryGetValue and TryGetError ----

    [Fact]
    public void TryGetValue_OnSuccess_ReturnsTrueAndTheValue()
    {
        var result = Result.Success(42);

        var found = result.TryGetValue(out var value);

        Assert.True(found);
        Assert.Equal(42, value);
    }

    [Fact]
    public void TryGetValue_OnFailure_ReturnsFalseAndTheDefault()
    {
        var valueType = Result.Failure<int>(NotFound());
        var referenceType = Result.Failure<string>(NotFound());

        Assert.False(valueType.TryGetValue(out var number));
        Assert.Equal(0, number);
        Assert.False(referenceType.TryGetValue(out var text));
        Assert.Null(text);
    }

    [Fact]
    public void TryGetError_OnFailure_ReturnsTrueAndTheError()
    {
        var error = NotFound();
        var result = Result.Failure<int>(error);

        var found = result.TryGetError(out var actual);

        Assert.True(found);
        Assert.Same(error, actual);
    }

    [Fact]
    public void TryGetError_OnSuccess_ReturnsFalseAndNull()
    {
        var result = Result.Success(42);

        var found = result.TryGetError(out var actual);

        Assert.False(found);
        Assert.Null(actual);
    }

    // ---- Nullability ----

    // The build treats warnings as errors, so the tests in this section that read a member
    // without a null check only compile if the nullability attributes are correct.

    [Fact]
    public void Value_IsDeclaredNullable()
    {
        // Without this, the compiler gives no warning when a caller reads Value without a check.
        var property = typeof(Result<string>).GetProperty(nameof(Result<string>.Value))!;

        var nullability = new NullabilityInfoContext().Create(property);

        Assert.Equal(NullabilityState.Nullable, nullability.ReadState);
    }

    [Fact]
    public void Value_IsNotNull_WhenIsSuccessIsTrue()
    {
        var result = Result.Success("Josh");

        var length = result.IsSuccess ? result.Value.Length : -1;

        Assert.Equal(4, length);
    }

    [Fact]
    public void Value_IsNotNull_WhenIsFailureIsFalse()
    {
        var result = Result.Success("Josh");

        var length = result.IsFailure ? -1 : result.Value.Length;

        Assert.Equal(4, length);
    }

    [Fact]
    public void Error_IsNotNull_WhenIsFailureIsTrue()
    {
        var result = Result.Failure<string>(NotFound());

        var code = result.IsFailure ? result.Error.Code : null;

        Assert.Equal("User.NotFound", code);
    }

    [Fact]
    public void Error_IsNotNull_WhenIsSuccessIsFalse()
    {
        var result = Result.Failure<string>(NotFound());

        var code = result.IsSuccess ? null : result.Error.Code;

        Assert.Equal("User.NotFound", code);
    }

    [Fact]
    public void TryGetValue_ValueIsNotNull_WhenItReturnsTrue()
    {
        var result = Result.Success("Josh");

        var length = result.TryGetValue(out var value) ? value.Length : -1;

        Assert.Equal(4, length);
    }
}