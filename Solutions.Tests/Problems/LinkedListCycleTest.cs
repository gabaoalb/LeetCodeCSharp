using Solutions.Models;
using Solutions.Problems;

namespace Solutions.Tests.Problems;

public class LinkedListCycleTest
{
    public LinkedListCycleSolution Solution { get; } = new();

    [Fact]
    public void Case1()
    {
        // Arrange
        var head = new ListNode<int>(3);
        var node2 = new ListNode<int>(2);
        var node0 = new ListNode<int>(0);
        var nodeNeg4 = new ListNode<int>(-4);
        head.Next = node2;
        node2.Next = node0;
        node0.Next = nodeNeg4;
        nodeNeg4.Next = node2; // Creates the cycle

        // Act
        bool condition = Solution.HasCycle(head);

        // Assert
        Assert.True(condition);
    }

    [Fact]
    public void Case2()
    {
        // Arrange
        var head = new ListNode<int>(1);
        var node2 = new ListNode<int>(2);
        head.Next = node2;
        node2.Next = head; // Creates the cycle

        // Act
        bool condition = Solution.HasCycle(head);

        // Assert
        Assert.True(condition);
    }

    [Fact]
    public void Case3()
    {
        // Arrange
        var head = new ListNode<int>(1);

        // Act
        bool condition = Solution.HasCycle(head);

        // Assert
        Assert.False(condition);
    }
}
