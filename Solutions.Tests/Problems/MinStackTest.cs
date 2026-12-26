using Solutions.Problems;

namespace Solutions.Tests.Problems;

public class MinStackTest
{
    [Fact]
    public void Case1()
    {
        // Arrange
        var stack = new MinStack();

        // Act
        stack.Push(-2);
        stack.Push(0);
        stack.Push(-3);

        // Assert
        Assert.Equal(-3, stack.GetMin());

        // Act
        stack.Pop();

        // Assert
        Assert.Equal(0, stack.Top());
        Assert.Equal(-2, stack.GetMin());
    }

    [Fact]
    public void Case2()
    {
        // Arrange
        var stack = new MinStack();

        // Act
        stack.Push(5);

        // Assert
        Assert.Equal(5, stack.Top());
        Assert.Equal(5, stack.GetMin());
        Assert.Equal(5, stack.Top());
        Assert.Equal(5, stack.GetMin());
    }

    [Fact]
    public void Case3()
    {
        // Arrange
        var stack = new MinStack();

        // Act
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);

        // Assert
        Assert.Equal(3, stack.Top());
        Assert.Equal(1, stack.GetMin());

        // Act
        stack.Pop();

        // Assert
        Assert.Equal(2, stack.Top());
        Assert.Equal(1, stack.GetMin());

        // Act
        stack.Pop();

        // Assert
        Assert.Equal(1, stack.Top());
        Assert.Equal(1, stack.GetMin());
    }

    [Fact]
    public void Case4()
    {
        // Arrange
        var stack = new MinStack();

        // Act
        stack.Push(3);
        stack.Push(2);
        stack.Push(1);

        // Assert
        Assert.Equal(1, stack.GetMin());

        // Act
        stack.Pop();

        // Assert
        Assert.Equal(2, stack.Top());
        Assert.Equal(2, stack.GetMin());

        // Act
        stack.Pop();

        // Assert
        Assert.Equal(3, stack.Top());
        Assert.Equal(3, stack.GetMin());
    }

    [Fact]
    public void Case5()
    {
        // Arrange
        var stack = new MinStack();

        // Act
        stack.Push(2);
        stack.Push(1);
        stack.Push(1);

        // Assert
        Assert.Equal(1, stack.GetMin());

        // Act
        stack.Pop();

        // Assert
        Assert.Equal(1, stack.Top());
        Assert.Equal(1, stack.GetMin());

        // Act
        stack.Pop();

        // Assert
        Assert.Equal(2, stack.GetMin());
    }

    [Fact]
    public void Case6()
    {
        // Arrange
        var stack = new MinStack();

        // Act
        stack.Push(int.MaxValue);
        stack.Push(int.MinValue);

        // Assert
        Assert.Equal(int.MinValue, stack.Top());
        Assert.Equal(int.MinValue, stack.GetMin());

        // Act
        stack.Pop();

        // Assert
        Assert.Equal(int.MaxValue, stack.Top());
        Assert.Equal(int.MaxValue, stack.GetMin());
    }

    [Fact]
    public void Case7()
    {
        // Arrange
        var stack = new MinStack();

        // Act
        stack.Push(-5);
        stack.Pop();
        stack.Push(10);

        // Assert
        Assert.Equal(10, stack.Top());
        Assert.Equal(10, stack.GetMin());

        // Act
        stack.Push(4);

        // Assert
        Assert.Equal(4, stack.Top());
        Assert.Equal(4, stack.GetMin());
    }
}
