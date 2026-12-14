namespace Assignment_03.Tests;

public class PrimeNumbersDetectionPureTests
{
    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(-100)]
    [InlineData(-7)]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(1)]
    public void IsPrime_NonPositiveAndOne_ReturnsFalse(int number)
    {
        Assert.False(ReflectionHelpers.InvokeIsPrime(number));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(7)]
    [InlineData(11)]
    [InlineData(13)]
    [InlineData(17)]
    [InlineData(19)]
    [InlineData(23)]
    [InlineData(29)]
    [InlineData(97)]
    [InlineData(7919)]
    [InlineData(1000000007)]
    [InlineData(int.MaxValue)] // 2^31 - 1 = 2,147,483,647 (Mersenne prime M31)
    public void IsPrime_PrimeNumbers_ReturnsTrue(int number)
    {
        Assert.True(ReflectionHelpers.InvokeIsPrime(number));
    }

    [Theory]
    [InlineData(4)]
    [InlineData(6)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(15)]
    [InlineData(25)]
    [InlineData(49)]
    [InlineData(100)]
    [InlineData(121)]
    [InlineData(169)]
    [InlineData(561)]           // Smallest Carmichael number (3 * 11 * 17)
    [InlineData(2147117569)]    // 46337^2: largest prime square in 32-bit signed int
    [InlineData(2147395600)]    // 46340^2: largest perfect square in 32-bit signed int
    [InlineData(int.MaxValue - 1)]
    public void IsPrime_CompositeNumbers_ReturnsFalse(int number)
    {
        Assert.False(ReflectionHelpers.InvokeIsPrime(number));
    }
}

[Collection("ConsoleTests")]
public class PrimeNumbersDetectionConsoleTests
{
    [Fact]
    public void Main_ValidPrimeCompositeInvalidAndCaseInsensitiveExit_PrintsExpectedMessages()
    {
        using var scope = new ConsoleTestScope("7\n12\nabc\n999999999999\nEXIT\n");

        ReflectionHelpers.InvokePrimeMain();

        var output = scope.Output.ToString();
        Assert.Contains("7 is a prime number.", output);
        Assert.Contains("12 is not a prime number.", output);
        Assert.Contains("Please enter a valid integer.", output);
    }

    [Fact]
    public void Main_WhitespaceAroundExit_IsNotTrimmedAndTreatedAsInvalidInteger()
    {
        // Documents current behavior: input.ToLower() == "exit" does not trim whitespace.
        // Flagged in docs/deep-review.md.
        using var scope = new ConsoleTestScope(" exit \nexit\n");

        ReflectionHelpers.InvokePrimeMain();

        var output = scope.Output.ToString();
        Assert.Contains("Please enter a valid integer.", output);
    }

    [Fact]
    public void Main_EofInput_ThrowsNullReferenceException()
    {
        // Documents current behavior (compiler warning CS8602):
        // Console.ReadLine() returns null on EOF and input.ToLower() dereferences null.
        // Flagged in docs/deep-review.md.
        using var scope = new ConsoleTestScope("");

        Assert.Throws<NullReferenceException>(() => ReflectionHelpers.InvokePrimeMain());
    }
}
