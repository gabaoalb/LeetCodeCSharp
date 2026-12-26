using Solutions.Models;
using Solutions.Problems;

namespace Solutions.Tests.Problems;

public class DiameterOfBinaryTreeTest
{
    public DiameterOfBinaryTreeSolution Solution { get; } = new();

    [Fact]
    public void Case1()
    {
        // Arrange
        int[] nums = [1, 2, 3, 4, 5];
        TreeNode? treeNode = TreeNode.FromArray(nums);
        int expected = 3;

        // Act
        int actual = Solution.DiameterOfBinaryTreeDFS(treeNode);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Case2()
    {
        // Arrange
        int[] nums = [1, 2];
        TreeNode? treeNode = TreeNode.FromArray(nums);
        int expected = 1;

        // Act
        int actual = Solution.DiameterOfBinaryTreeDFS(treeNode);

        // Assert
        Assert.Equal(expected, actual);
    }
}
