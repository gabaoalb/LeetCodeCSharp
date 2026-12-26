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
        int expected = 4;

        // Act
        var actual = Solution.SearchIterative(nums, target);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Case2()
    {
        // Arrange
        int[] nums = [-1, 0, 3, 5, 9, 12];
        int target = 2;
        int expected = -1;

        // Act
        var actual = Solution.SearchIterative(nums, target);

        // Assert
        Assert.Equal(expected, actual);
    }
}
