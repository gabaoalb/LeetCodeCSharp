using Solutions.Models;
using Solutions.Problems;

namespace Solutions.Tests.Problems;

public class InvertBinaryTreeTest
{
    public InvertBinaryTreeSolution Solution { get; } = new();

    [Fact]
    public void Case1()
    {
        // Arrange
        int[] tree = [4, 2, 7, 1, 3, 6, 9];
        TreeNode? treeNode = TreeNode.FromArrayIterative(tree);
        int[] expected = [4, 7, 2, 9, 6, 3, 1];

        // Act
        TreeNode? resultTree = Solution.InvertTree(treeNode);
        int[] actual = TreeNode.ToArray(resultTree);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Case2()
    {
        // Arrange
        int[] tree = [2, 1, 3];
        TreeNode? treeNode = TreeNode.FromArray(tree);
        int[] expected = [2, 3, 1];

        // Act
        TreeNode? resultTree = Solution.InvertTree(treeNode);
        int[] actual = TreeNode.ToArray(resultTree);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Case3()
    {
        // Arrange
        int[] tree = [];
        TreeNode? treeNode = TreeNode.FromArray(tree);
        int[] expected = [];

        // Act
        TreeNode? resultTree = Solution.InvertTree(treeNode);
        int[] actual = TreeNode.ToArray(resultTree);

        // Assert
        Assert.Equal(expected, actual);
    }
}
