using Solutions.Problems;

namespace Solutions.Tests.Problems;

public class ContainerWithMostWaterTest
{
    public ContainerWithMostWaterSolution Solution { get; } = new();

    [Fact]
    public void Case1()
    {
        // Arrange
        int[] height = [1, 8, 6, 2, 5, 4, 8, 3, 7];
        int expected = 49;

        // Act
        int actual = Solution.MaxArea(height);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Case2()
    {
        // Arrange
        int[] height = [1, 1];
        int expected = 1;

        // Act
        int actual = Solution.MaxArea(height);

        // Assert
        Assert.Equal(expected, actual);
    }
}
