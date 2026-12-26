using Solutions.Models;
using Solutions.Problems;

namespace Solutions.Tests.Problems;

public class MaximumDepthOfBinaryTreeTest
{
    public MaximumDepthOfBinaryTreeSolution Solution { get; } = new();

    [Fact]
    public void Case1()
    {
        // Arrange
        List<int?> nums = [3, 9, 20, null, null, 15, 7];
        TreeNode? treeNode = TreeNode.FromList(nums);
        int expected = 3;

        // Act
        int actual = Solution.MaxDepth(treeNode);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Case2()
    {
        // Arrange
        List<int?> nums = [1, null, 2];
        TreeNode? treeNode = TreeNode.FromList(nums);
        int expected = 2;

        // Act
        int actual = Solution.MaxDepth(treeNode);

        // Assert
        Assert.Equal(expected, actual);
    }
}
