using Solutions.Problems;

namespace Solutions.Tests.Problems;

public class ImplementStackUsingQueuesTest
{
    [Fact]
    public void Case1()
    {
        // Arrange
        var stack = new MyStack();

        // Assert
        Assert.True(stack.Empty());

        // Act
        stack.Push(1);

        // Assert
        Assert.False(stack.Empty());
        Assert.Equal(1, stack.Top());

        // Act
        stack.Push(2);

        // Assert
        Assert.Equal(2, stack.Top());
        Assert.Equal(2, stack.Pop());
        Assert.Equal(1, stack.Top());
        Assert.Equal(1, stack.Pop());
        Assert.True(stack.Empty());
    }

    [Fact]
    public void Case2()
    {
        // Arrange
        var stack = new MyStack();

        // Act
        for (int i = 0; i < 10; i++)
        {
            stack.Push(i);
        }

        // Assert
        for (int i = 9; i >= 0; i--)
        {
            Assert.Equal(i, stack.Pop());
        }
        Assert.True(stack.Empty());
    }

    [Fact]
    public void Case3()
    {
        // Arrange
        var stack = new MyStack();

        // Act
        stack.Push(5);

        // Assert
        Assert.Equal(5, stack.Top());
        Assert.Equal(5, stack.Top());
        Assert.False(stack.Empty());
    }

    [Fact]
    public void Case4()
    {
        // Arrange
        var stack = new MyStack();

        // Act
        bool condition = stack.Empty();

        // Assert
        Assert.True(condition);
    }
}
