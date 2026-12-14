namespace Assignment_03.Tests;

[Collection("ConsoleTests")]
public class FizzBuzzGameTests
{
    [Fact]
    public void FizzBuzz_One_PrintsOnlyOne()
    {
        using var scope = new ConsoleTestScope();

        ReflectionHelpers.InvokeFizzBuzz(1);

        Assert.Equal(new[] { "1" }, scope.GetOutputLines());
    }

    [Fact]
    public void FizzBuzz_Fifteen_PrintsStandardFizzBuzzSequence()
    {
        using var scope = new ConsoleTestScope();

        ReflectionHelpers.InvokeFizzBuzz(15);

        string[] expected =
        {
            "1", "2", "Fizz", "4", "Buzz",
            "Fizz", "7", "8", "Fizz", "Buzz",
            "11", "Fizz", "13", "14", "FizzBuzz"
        };
        Assert.Equal(expected, scope.GetOutputLines());
    }

    [Fact]
    public void FizzBuzz_Thirty_ClassifiesMultiplesOf3And5Correctly()
    {
        using var scope = new ConsoleTestScope();

        ReflectionHelpers.InvokeFizzBuzz(30);

        var lines = scope.GetOutputLines();
        Assert.Equal(30, lines.Length);
        Assert.Equal("FizzBuzz", lines[14]); // 15
        Assert.Equal("FizzBuzz", lines[29]); // 30
        Assert.Equal("Fizz", lines[26]);     // 27
        Assert.Equal("Buzz", lines[24]);     // 25
        Assert.Equal("29", lines[28]);       // 29
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-15)]
    [InlineData(int.MinValue)]
    public void FizzBuzz_NonPositiveNumber_ProducesNoOutput(int number)
    {
        // Documents current behavior: for (int i = 1; i <= number; i++) executes 0 times
        // with no validation error message. Ambiguity noted in docs/deep-review.md.
        // Note: int.MaxValue is deliberately omitted because i++ overflows int.MaxValue to
        // int.MinValue and causes an infinite loop (documented in docs/deep-review.md).
        using var scope = new ConsoleTestScope();

        ReflectionHelpers.InvokeFizzBuzz(number);

        Assert.Empty(scope.GetOutputLines());
    }

    [Fact]
    public void Main_ValidInputInvalidInputAndExit_PrintsExpectedOutput()
    {
        using var scope = new ConsoleTestScope("5\nnotanumber\n2147483648\nExIt\n");

        ReflectionHelpers.InvokeFizzBuzzMain();

        var output = scope.Output.ToString();
        Assert.Contains("Fizz", output);
        Assert.Contains("Buzz", output);
        Assert.Contains("Please enter a valid integer.", output);
    }

    [Fact]
    public void Main_WhitespaceAroundExit_IsNotTrimmedAndTreatedAsInvalidInteger()
    {
        // Documents current behavior: input.ToLower() == "exit" does not trim whitespace.
        // Flagged in docs/deep-review.md.
        using var scope = new ConsoleTestScope(" exit \nexit\n");

        ReflectionHelpers.InvokeFizzBuzzMain();

        Assert.Contains("Please enter a valid integer.", scope.Output.ToString());
    }

    [Fact]
    public void Main_EofInput_ThrowsNullReferenceException()
    {
        // Documents current behavior (compiler warning CS8602):
        // Console.ReadLine() returns null on EOF and input.ToLower() dereferences null.
        // Flagged in docs/deep-review.md.
        using var scope = new ConsoleTestScope("");

        Assert.Throws<NullReferenceException>(() => ReflectionHelpers.InvokeFizzBuzzMain());
    }
}
