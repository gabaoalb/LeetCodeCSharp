using Solutions.Problems;

namespace Solutions.Tests.Problems;

public class LongestConsecutiveSequenceTest
{
    public LongestConsecutiveSequenceSolution Solution { get; } = new();

    [Fact]
    public void Case1()
    {
        // Arrange
        int[] nums = [100, 4, 200, 1, 3, 2];
        int expected = 4;

        // Act
        int actual = Solution.LongestConsecutiveHashMap(nums);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Case2()
    {
        // Arrange
        int[] nums = [0, 3, 7, 2, 5, 8, 4, 6, 0, 1];
        int expected = 9;

        // Act
        int actual = Solution.LongestConsecutiveHashMap(nums);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Case3()
    {
        // Arrange
        int[] nums = [1, 0, 1, 2];
        int expected = 3;

        // Act
        int actual = Solution.LongestConsecutiveHashMap(nums);

        // Assert
        Assert.Equal(expected, actual);
    }
}
