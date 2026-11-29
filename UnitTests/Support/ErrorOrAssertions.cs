using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TestSupport;

public static class ErrorOrAssertions
{
    public static T ShouldSucceed<T>(this ErrorOr<T> result)
    {
        if (result.IsError)
            Assert.Fail($"Expected success but got: {Describe(result.Errors)}");

        return result.Value;
    }

    // Compares error codes, so the tests use the real error catalogs instead of copied strings.
    public static void ShouldFailWith<T>(this ErrorOr<T> result, Error expected)
    {
        if (!result.IsError)
            Assert.Fail($"Expected error '{expected.Code}' but the call succeeded.");

        if (result.Errors.All(e => e.Code != expected.Code))
            Assert.Fail($"Expected error '{expected.Code}' but got: {Describe(result.Errors)}");
    }

    // Validation errors use the property name as their code.
    public static void ShouldFailValidation<T>(this ErrorOr<T> result, params string[] properties)
    {
        if (!result.IsError)
            Assert.Fail("Expected validation errors but the call succeeded.");

        Assert.All(result.Errors, e =>
            Assert.True(e.Type == ErrorType.Validation, $"Expected only validation errors but got {e.Code} ({e.Type})."));

        foreach (var property in properties)
            if (result.Errors.All(e => e.Code != property))
                Assert.Fail($"Expected a validation error for '{property}' but got: {Describe(result.Errors)}");
    }

    private static string Describe(IEnumerable<Error> errors) =>
        string.Join("; ", errors.Select(e => $"{e.Code} ({e.Type})"));
}