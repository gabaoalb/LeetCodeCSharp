using Solutions.Problems;

namespace Solutions.Tests.Problems;

public class ProductOfArrayExceptSelfTest
{
    private ProductOfArrayExceptSelfSolution Solution { get; } = new();

    [Fact]
    public void Case1()
    {
        // Arrange
        int[] nums = [1, 2, 3, 4];
        int[] expected = [24, 12, 8, 6];

        // Act
        int[] actual = Solution.ProductExceptSelf(nums);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Case2()
    {
        // Arrange
        int[] nums = [-1, 1, 0, -3, 3];
        int[] expected = [0, 0, 9, 0, 0];

        // Act
        int[] actual = Solution.ProductExceptSelf(nums);

        // Assert
        Assert.Equal(expected, actual);
    }
}
