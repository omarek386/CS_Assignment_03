using System.Reflection;
using testSystem.classes;

namespace Assignment_03.Tests;

/// <summary>
/// Serializes all tests that redirect <see cref="Console.In"/> or <see cref="Console.Out"/>
/// so concurrent test execution never interferes with standard streams.
/// </summary>
[CollectionDefinition("ConsoleTests", DisableParallelization = true)]
public class ConsoleTestCollection
{
}

/// <summary>
/// Temporarily redirects <see cref="Console.In"/> and <see cref="Console.Out"/> and restores
/// the original streams on disposal.
/// </summary>
internal sealed class ConsoleTestScope : IDisposable
{
    private readonly TextReader _originalIn;
    private readonly TextWriter _originalOut;

    public StringWriter Output { get; }

    public ConsoleTestScope(string input = "")
    {
        _originalIn = Console.In;
        _originalOut = Console.Out;
        Output = new StringWriter();

        Console.SetIn(new StringReader(input));
        Console.SetOut(Output);
    }

    public string[] GetOutputLines() =>
        Output.ToString()
            .Replace("\r\n", "\n")
            .Split('\n', StringSplitOptions.RemoveEmptyEntries);

    public void Dispose()
    {
        Console.SetIn(_originalIn);
        Console.SetOut(_originalOut);
        Output.Dispose();
    }
}

/// <summary>
/// Reflection accessors allowing tests to invoke non-public application methods and inspect
/// private <see cref="Test"/> fields without modifying application source code.
/// </summary>
internal static class ReflectionHelpers
{
    private static readonly MethodInfo IsPrimeMethod = GetStaticMethod(
        assemblyName: "PrimeNumbersDetection",
        typeName: "PrimeNumbersDetection.Program",
        methodName: "IsPrime");

    private static readonly MethodInfo PrimeMainMethod = GetStaticMethod(
        assemblyName: "PrimeNumbersDetection",
        typeName: "PrimeNumbersDetection.Program",
        methodName: "Main");

    private static readonly MethodInfo FizzBuzzMethod = GetStaticMethod(
        assemblyName: "FizzBuzzGame",
        typeName: "FizzBuzzGame.Program",
        methodName: "fizzBuzz");

    private static readonly MethodInfo FizzBuzzMainMethod = GetStaticMethod(
        assemblyName: "FizzBuzzGame",
        typeName: "FizzBuzzGame.Program",
        methodName: "Main");

    private static readonly MethodInfo TestSystemMainMethod = GetStaticMethod(
        assemblyName: "testSystem",
        typeName: "testSystem.Program",
        methodName: "Main");

    private static readonly FieldInfo QuestionsField =
        typeof(Test).GetField("questions", BindingFlags.Instance | BindingFlags.NonPublic)
        ?? throw new InvalidOperationException("Field Test.questions not found.");

    private static readonly FieldInfo AnswersField =
        typeof(Test).GetField("answers", BindingFlags.Instance | BindingFlags.NonPublic)
        ?? throw new InvalidOperationException("Field Test.answers not found.");

    private static readonly FieldInfo NumberOfQuestionsField =
        typeof(Test).GetField("numberOfQuestions", BindingFlags.Instance | BindingFlags.NonPublic)
        ?? throw new InvalidOperationException("Field Test.numberOfQuestions not found.");

    public static bool InvokeIsPrime(int number) =>
        (bool)InvokeUnwrappingExceptions(IsPrimeMethod, new object[] { number })!;

    public static void InvokePrimeMain(string[]? args = null) =>
        InvokeUnwrappingExceptions(PrimeMainMethod, new object[] { args ?? Array.Empty<string>() });

    public static void InvokeFizzBuzz(int number) =>
        InvokeUnwrappingExceptions(FizzBuzzMethod, new object[] { number });

    public static void InvokeFizzBuzzMain(string[]? args = null) =>
        InvokeUnwrappingExceptions(FizzBuzzMainMethod, new object[] { args ?? Array.Empty<string>() });

    public static void InvokeTestSystemMain() =>
        InvokeUnwrappingExceptions(TestSystemMainMethod, Array.Empty<object>());

    public static List<string> GetQuestions(Test test) =>
        (List<string>)QuestionsField.GetValue(test)!;

    public static List<int> GetAnswers(Test test) =>
        (List<int>)AnswersField.GetValue(test)!;

    public static short GetNumberOfQuestions(Test test) =>
        (short)NumberOfQuestionsField.GetValue(test)!;

    private static MethodInfo GetStaticMethod(string assemblyName, string typeName, string methodName)
    {
        var assembly = Assembly.Load(assemblyName);
        var type = assembly.GetType(typeName)
            ?? throw new InvalidOperationException($"Type '{typeName}' not found in '{assemblyName}'.");
        return type.GetMethod(methodName, BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)
            ?? throw new InvalidOperationException($"Method '{methodName}' not found on '{typeName}'.");
    }

    private static object? InvokeUnwrappingExceptions(MethodInfo method, object?[] parameters)
    {
        try
        {
            return method.Invoke(null, parameters);
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
            throw;
        }
    }
}
