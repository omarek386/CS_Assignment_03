using testSystem.classes;

namespace Assignment_03.Tests;

public class UserRecordTests
{
    [Fact]
    public void User_RecordEquality_ComparesUsernameAndPasswordByValue()
    {
        var user1 = new User { userName = "admin", password = "secret" };
        var user2 = new User { userName = "admin", password = "secret" };
        var user3 = new User { userName = "admin", password = "other" };

        Assert.Equal(user1, user2);
        Assert.NotEqual(user1, user3);
    }

    [Fact]
    public void User_ToString_IncludesPlaintextPasswordByDefault()
    {
        // Documents current behavior of `record class User` with a public `password` field:
        // compiler-synthesized ToString() exposes the password in plaintext.
        // Flagged in docs/deep-review.md.
        var user = new User { userName = "admin", password = "demo-password" };

        Assert.Contains("demo-password", user.ToString());
    }
}

[Collection("ConsoleTests")]
public class UserLoginTests
{
    [Fact]
    public void LigonIn_MatchingCredentials_ReturnsTrueAndPrintsSuccess()
    {
        var user = new User { userName = "admin", password = "admin" };
        using var scope = new ConsoleTestScope("admin\nadmin\n");

        var result = user.ligonIn();

        Assert.True(result);
        Assert.Contains("Login successful! Starting the test...", scope.Output.ToString());
    }

    [Theory]
    [InlineData("admin\nwrong\n")]
    [InlineData("wrong\nadmin\n")]
    [InlineData("Admin\nadmin\n")]
    [InlineData("admin\nAdmin\n")]
    [InlineData(" admin \nadmin\n")]
    [InlineData("")]
    public void LigonIn_InvalidCaseMismatchWhitespaceOrEof_ReturnsFalse(string consoleInput)
    {
        var user = new User { userName = "admin", password = "admin" };
        using var scope = new ConsoleTestScope(consoleInput);

        var result = user.ligonIn();

        Assert.False(result);
        Assert.DoesNotContain("Login successful!", scope.Output.ToString());
    }
}
