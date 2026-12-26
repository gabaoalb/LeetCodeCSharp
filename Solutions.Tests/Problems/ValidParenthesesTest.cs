using Solutions.Problems;

namespace Solutions.Tests.Problems;

public class ValidParenthesesTest
{
    public ValidParenthesesSolution Solution { get; } = new();

    [Fact]
    public void Case1()
    {
        // Arrange
        string s = "()";

        // Act
        bool condition = Solution.IsValid(s);

        // Assert
        Assert.True(condition);
    }

    [Fact]
    public void Case2()
    {
        // Arrange
        string s = "()[]{}";

        // Act
        bool condition = Solution.IsValid(s);

        // Assert
        Assert.True(condition);
    }

    [Fact]
    public void Case3()
    {
        // Arrange
        string s = "(]";

        // Act
        bool condition = Solution.IsValid(s);

        // Assert
        Assert.False(condition);
    }

    [Fact]
    public void Case4()
    {
        // Arrange
        string s = "([])";

        // Act
        bool condition = Solution.IsValid(s);

        // Assert
        Assert.True(condition);
    }

    [Fact]
    public void Case5()
    {
        // Arrange
        string s = "([)]";

        // Act
        bool condition = Solution.IsValid(s);

        // Assert
        Assert.False(condition);
    }
}
