using Solutions.Problems;

namespace Solutions.Tests.Problems;

public class LargestRectangleInHistogramTest
{
    public LargestRectangleInHistogramSolution Solution { get; } = new();

    [Fact]
    public void Case1()
    {
        // Arrange
        int[] heights = [2, 1, 5, 6, 2, 3];
        int expected = 10;

        // Act
        int actual = Solution.LargestRectangleExpands(heights);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Case2()
    {
        // Arrange
        int[] heights = [2, 4];
        int expected = 4;

        // Act
        int actual = Solution.LargestRectangleExpands(heights);

        // Assert
        Assert.Equal(expected, actual);
    }
}
