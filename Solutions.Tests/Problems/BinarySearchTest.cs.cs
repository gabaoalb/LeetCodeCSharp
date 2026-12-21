using Solutions.Problems;

namespace Solutions.Tests.Problems;

public class BinarySearchTest
{
    public BinarySearchSolution Solution { get; } = new();

    [Fact]
    public void Case1()
    {
        // Arrange
        int[] nums = [-1, 0, 3, 5, 9, 12];
        int target = 9;
        int output = 4;

        // Act
        var result = Solution.SearchIterative(nums, target);

        // Assert
        Assert.Equal(output, result);
    }

    [Fact]
    public void Case2()
    {
        // Arrange
        int[] nums = [-1, 0, 3, 5, 9, 12];
        int target = 2;
        int output = -1;

        // Act
        var result = Solution.SearchIterative(nums, target);

        // Assert
        Assert.Equal(output, result);
    }
}
