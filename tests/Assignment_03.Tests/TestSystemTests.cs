using System.Numerics;
using System.Text.RegularExpressions;
using testSystem.classes;

namespace Assignment_03.Tests;

public class TestQuestionGenerationTests
{
    private static readonly Regex QuestionPattern =
        new(@"^(\d+) (\+|-|\*|/|\*\*|%) (\d+) = \?$", RegexOptions.Compiled);

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(25)]
    public void GenerateQuestions_PositiveCount_PopulatesMatchingQuestionsAndAnswersCount(short count)
    {
        var test = new Test();

        test.generateQuestions(count);

        var questions = ReflectionHelpers.GetQuestions(test);
        var answers = ReflectionHelpers.GetAnswers(test);

        Assert.Equal(count, ReflectionHelpers.GetNumberOfQuestions(test));
        Assert.Equal(count, questions.Count);
        Assert.Equal(count, answers.Count);
    }

    [Fact]
    public void GenerateQuestions_NonExponentiationOperators_ComputeExactIntegerAnswers()
    {
        var test = new Test();
        test.generateQuestions(300);

        var questions = ReflectionHelpers.GetQuestions(test);
        var answers = ReflectionHelpers.GetAnswers(test);
        var seenOps = new HashSet<string>();

        for (int i = 0; i < questions.Count; i++)
        {
            var match = QuestionPattern.Match(questions[i]);
            Assert.True(match.Success, $"Question '{questions[i]}' did not match expected format.");

            int num1 = int.Parse(match.Groups[1].Value);
            string op = match.Groups[2].Value;
            int num2 = int.Parse(match.Groups[3].Value);

            Assert.InRange(num1, 1, 100);
            Assert.InRange(num2, 1, 100);
            seenOps.Add(op);

            if (op == "**")
            {
                // Covered separately by GenerateQuestions_ExponentiationAnswers_ShouldMatchMathematicalPower.
                continue;
            }

            int expected = op switch
            {
                "+" => num1 + num2,
                "-" => num1 - num2,
                "*" => num1 * num2,
                "/" => num1 / num2,
                "%" => num1 % num2,
                _ => throw new InvalidOperationException($"Unexpected operator '{op}'.")
            };

            Assert.Equal(expected, answers[i]);
        }

        // Sanity check that the sample exercised standard non-exponentiation operators.
        Assert.Contains("+", seenOps);
        Assert.Contains("-", seenOps);
        Assert.Contains("*", seenOps);
        Assert.Contains("/", seenOps);
        Assert.Contains("%", seenOps);
    }

    [Fact]
    public void GenerateQuestions_ExponentiationAnswers_ShouldMatchMathematicalPower()
    {
        // Expected-behavior test documenting a confirmed bug (flagged in docs/deep-review.md):
        // Test.generateQuestions generates num1, num2 in [1, 100] and computes
        // `(int)Math.Pow(num1, num2)`, which overflows 32-bit `int` for 93.10% of operand pairs
        // (saturating to int.MaxValue = 2147483647 on .NET 10 x64; unchecked double->int
        // overflow produces an unspecified value per the C# language specification).
        // The clear spec from the question string `"{num1} ** {num2} = ?"` requires the stored
        // answer to equal the mathematical power num1^num2.
        var test = new Test();
        test.generateQuestions(300);

        var questions = ReflectionHelpers.GetQuestions(test);
        var answers = ReflectionHelpers.GetAnswers(test);

        int exponentiationCount = 0;
        for (int i = 0; i < questions.Count; i++)
        {
            var match = QuestionPattern.Match(questions[i]);
            Assert.True(match.Success);

            string op = match.Groups[2].Value;
            if (op != "**") continue;

            exponentiationCount++;
            int num1 = int.Parse(match.Groups[1].Value);
            int num2 = int.Parse(match.Groups[3].Value);
            BigInteger expectedPower = BigInteger.Pow(num1, num2);

            Assert.True(
                new BigInteger(answers[i]) == expectedPower,
                $"Question '{questions[i]}' stored answer {answers[i]}, but expected mathematical value {expectedPower}.");
        }

        Assert.True(exponentiationCount > 0, "Expected at least one '**' question in 300 generated questions.");
    }

    [Fact]
    public void GenerateQuestions_CalledTwiceOnSameInstance_ShouldReplacePreviousQuestions()
    {
        // Expected-behavior test documenting a confirmed bug (flagged in docs/deep-review.md):
        // Calling generateQuestions() a second time updates `this.numberOfQuestions` without
        // clearing `questions` and `answers`, leaving stale entries at indices 0..numberOfQuestions-1
        // so startTest() asks the old questions instead of the newly generated ones.
        var test = new Test();

        test.generateQuestions(3);
        test.generateQuestions(2);

        Assert.Equal(2, ReflectionHelpers.GetNumberOfQuestions(test));
        Assert.Equal(2, ReflectionHelpers.GetQuestions(test).Count);
        Assert.Equal(2, ReflectionHelpers.GetAnswers(test).Count);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void GenerateQuestions_ZeroOrNegativeCount_StoresValueAndGeneratesNoQuestions(short count)
    {
        // Documents current behavior: no bounds validation rejects <= 0.
        // Flagged in docs/deep-review.md.
        var test = new Test();

        test.generateQuestions(count);

        Assert.Equal(count, ReflectionHelpers.GetNumberOfQuestions(test));
        Assert.Empty(ReflectionHelpers.GetQuestions(test));
        Assert.Empty(ReflectionHelpers.GetAnswers(test));
    }
}

[Collection("ConsoleTests")]
public class TestExecutionAndProgramTests
{
    [Fact]
    public void StartTest_AllCorrectAnswers_ScoresFullMarks()
    {
        var test = new Test();
        test.generateQuestions(4);
        var answers = ReflectionHelpers.GetAnswers(test);
        var input = string.Join("\n", answers) + "\n";

        using var scope = new ConsoleTestScope(input);
        test.startTest();

        var output = scope.Output.ToString();
        Assert.Contains("Test completed! Your score is 4 out of 4", output);
        Assert.DoesNotContain("Wrong!", output);
        Assert.DoesNotContain("Invalid input!", output);
    }

    [Fact]
    public void StartTest_MixedCorrectWrongAndInvalidAnswers_ReportsExactScoreAndFeedback()
    {
        var test = new Test();
        test.generateQuestions(3);
        var answers = ReflectionHelpers.GetAnswers(test);

        // Q0: correct, Q1: guaranteed wrong integer, Q2: non-integer invalid input
        int wrongAnswer = answers[1] == 0 ? 1 : answers[1] - 1;
        var input = $"{answers[0]}\n{wrongAnswer}\nnot-an-int\n";

        using var scope = new ConsoleTestScope(input);
        test.startTest();

        var output = scope.Output.ToString();
        Assert.Contains("Correct!", output);
        Assert.Contains($"Wrong! The correct answer is {answers[1]}", output);
        Assert.Contains($"Invalid input! The correct answer is {answers[2]}", output);
        Assert.Contains("Test completed! Your score is 1 out of 3", output);
    }

    [Fact]
    public void StartTest_EofDuringQuiz_TreatsRemainingAsInvalidWithoutThrowing()
    {
        var test = new Test();
        test.generateQuestions(2);

        using var scope = new ConsoleTestScope("");
        test.startTest();

        var output = scope.Output.ToString();
        Assert.Contains("Invalid input! The correct answer is", output);
        Assert.Contains("Test completed! Your score is 0 out of 2", output);
    }

    [Fact]
    public void StartTest_BeforeGenerateQuestions_PrintsZeroOutOfZero()
    {
        var test = new Test();

        using var scope = new ConsoleTestScope();
        test.startTest();

        Assert.Contains("Test completed! Your score is 0 out of 0", scope.Output.ToString());
    }

    [Fact]
    public void StartTest_AfterNegativeQuestionCount_PrintsNegativeDenominatorInSummary()
    {
        // Documents current behavior when generateQuestions receives a negative short.
        // Flagged in docs/deep-review.md.
        var test = new Test();
        test.generateQuestions(-3);

        using var scope = new ConsoleTestScope();
        test.startTest();

        Assert.Contains("Test completed! Your score is 0 out of -3", scope.Output.ToString());
    }

    [Fact]
    public void ProgramMain_ThreeFailedLogins_ExitsGracefullyAfterLockout()
    {
        using var scope = new ConsoleTestScope("bad\nbad\nbad\nbad\nbad\nbad\n");

        ReflectionHelpers.InvokeTestSystemMain();

        var output = scope.Output.ToString();
        Assert.Contains("Invalid credentials. You have 2 tries left.", output);
        Assert.Contains("Invalid credentials. You have 1 tries left.", output);
        Assert.Contains("Invalid credentials. You have 0 tries left.", output);
        Assert.Contains("No more tries left. Exiting the system.", output);
    }

    [Fact]
    public void ProgramMain_InvalidQuestionCountAfterLogin_RethrowsFormatException()
    {
        // Documents current behavior: short.Parse throws FormatException and catch block rethrows.
        // Flagged in docs/deep-review.md.
        using var scope = new ConsoleTestScope("admin\nadmin\nabc\n");

        Assert.Throws<FormatException>(() => ReflectionHelpers.InvokeTestSystemMain());
        Assert.Contains("An error occurred while generating the test.", scope.Output.ToString());
    }

    [Fact]
    public void ProgramMain_EofForQuestionCountAfterLogin_RethrowsArgumentNullException()
    {
        // Documents current behavior (compiler warning CS8604):
        // Console.ReadLine() returns null on EOF and short.Parse(null) throws ArgumentNullException.
        // Flagged in docs/deep-review.md.
        using var scope = new ConsoleTestScope("admin\nadmin\n");

        Assert.Throws<ArgumentNullException>(() => ReflectionHelpers.InvokeTestSystemMain());
        Assert.Contains("An error occurred while generating the test.", scope.Output.ToString());
    }
}
