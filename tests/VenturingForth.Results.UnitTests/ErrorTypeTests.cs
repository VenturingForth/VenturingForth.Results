namespace VenturingForth.Results.UnitTests;

public class ErrorTypeTests
{
    [Fact]
    public void ErrorType_HasExactlyTheSpecifiedMembers()
    {
        string[] expected =
        [
            "Failure",
            "Validation",
            "NotFound",
            "Conflict",
            "Unauthorised",
            "Forbidden",
            "Unexpected",
        ];

        var actual = Enum.GetNames<ErrorType>();

        Assert.Equal(expected.Order(), actual.Order());
    }
}
