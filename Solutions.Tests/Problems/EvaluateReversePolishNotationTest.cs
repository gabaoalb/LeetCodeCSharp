using Solutions.Problems;

namespace Solutions.Tests.Problems;

public class EvaluateReversePolishNotationTest
{
    public EvaluateReversePolishNotationSolution Solution { get; } = new();

    [Fact]
    public void Case1()
    {
        // Arrange
        string[] tokens = ["2", "1", "+", "3", "*"];
        int expected = 9;

        // Act
        int actual = Solution.EvalRPN(tokens);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Case2()
    {
        // Arrange
        string[] tokens = ["4", "13", "5", "/", "+"];
        int expected = 6;

        // Act
        int actual = Solution.EvalRPN(tokens);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Case3()
    {
        // Arrange
        string[] tokens = ["10", "6", "9", "3", "+", "-11", "*", "/", "*", "17", "+", "5", "+"];
        int expected = 22;

        // Act
        int actual = Solution.EvalRPN(tokens);

        // Assert
        Assert.Equal(expected, actual);
    }
}
