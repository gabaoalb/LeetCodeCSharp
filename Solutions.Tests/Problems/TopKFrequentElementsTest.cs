using Solutions.Problems;

namespace Solutions.Tests.Problems;

public class TopKFrequentElementsTest
{
    public TopKFrequentElementsSolution Solution { get; } = new();

    [Fact]
    public void Case1()
    {
        // Arrange
        int[] nums = [1, 1, 1, 2, 2, 3];
        int k = 2;
        int[] expected = [1, 2];

        // Act
        int[] actual = Solution.TopKFrequentBucket(nums, k);

        // Assert
        Assert.Equal(expected.OrderBy(x => x), actual.OrderBy(x => x));
    }

    [Fact]
    public void Case2()
    {
        // Arrange
        int[] nums = [1];
        int k = 1;
        int[] expected = [1];

        // Act
        int[] actual = Solution.TopKFrequentBucket(nums, k);

        // Assert
        Assert.Equal(expected.OrderBy(x => x), actual.OrderBy(x => x));
    }

    [Fact]
    public void Case3()
    {
        // Arrange
        int[] nums = [1, 2, 1, 2, 1, 2, 3, 1, 3, 2];
        int k = 2;
        int[] expected = [1, 2];

        // Act
        int[] actual = Solution.TopKFrequentBucket(nums, k);

        // Assert
        Assert.Equal(expected.OrderBy(x => x), actual.OrderBy(x => x));
    }
}
