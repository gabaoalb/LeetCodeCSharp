using Solutions.Problems;

namespace Solutions.Tests.Problems;

public class ThreeSumTest
{
    public ThreeSumSolution Solution { get; } = new();

    [Fact]
    public void Case1()
    {
        // Arrange
        int[] nums = [-1, 0, 1, 2, -1, -4];
        List<IList<int>> expected =
        [
            [-1, -1, 2],
            [-1, 0, 1],
        ];

        // Act
        IList<IList<int>> actual = Solution.ThreeSum(nums);

        // Assert
        Assert.Equal(expected.Count, actual.Count);
        Assert.All(expected, triplet => Assert.Contains(triplet, actual));
    }

    [Fact]
    public void Case2()
    {
        // Arrange
        int[] nums = [0, 1, 1];
        List<IList<int>> expected = [];

        // Act
        IList<IList<int>> actual = Solution.ThreeSum(nums);

        // Assert
        Assert.Equal(expected.Count, actual.Count);
    }

    [Fact]
    public void Case3()
    {
        // Arrange
        int[] nums = [0, 0, 0];
        List<IList<int>> expected =
        [
            [0, 0, 0],
        ];

        // Act
        IList<IList<int>> actual = Solution.ThreeSum(nums);

        // Assert
        Assert.Equal(expected.Count, actual.Count);
        Assert.All(expected, triplet => Assert.Contains(triplet, actual));
    }
}
