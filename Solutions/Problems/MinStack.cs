namespace Solutions.Problems;

public class MinStack
{
    private readonly Stack<int> _stack;
    private readonly Stack<int> _minStack;

    /// <summary>
    /// Initializes a stack of values and a second stack tracking successive minimum values.
    /// <para>
    /// Time is O(1). Auxiliary space is O(1) for initialization.
    /// </para>
    /// </summary>
    public MinStack()
    {
        _stack = [];
        _minStack = [];
    }

    /// <summary>
    /// Pushes a value and records it on the minimum stack if it is less than or equal
    /// to the current minimum, preserving duplicate minimum values.
    /// <para>
    /// Amortized time is O(1). Auxiliary space is O(n) for the two stacks after n pushes.
    /// </para>
    /// </summary>
    public void Push(int val)
    {
        _stack.Push(val);
        if (_minStack.Count == 0 || val <= _minStack.Peek())
            _minStack.Push(val);
    }

    /// <summary>
    /// Removes the top value and removes the corresponding minimum entry when the popped
    /// value equals the current minimum.
    /// <para>
    /// Time is O(1). Auxiliary space is O(1) for the operation.
    /// </para>
    /// </summary>
    public void Pop()
    {
        var popped = _stack.Pop();
        if (_minStack.Count > 0 && popped == _minStack.Peek())
            _minStack.Pop();
    }

    /// <summary>
    /// Returns the value at the top of the stack.
    /// <para>
    /// Time is O(1). Auxiliary space is O(1).
    /// </para>
    /// </summary>
    public int Top() => _stack.Peek();

    /// <summary>
    /// Returns the current minimum from the top of the minimum stack.
    /// <para>
    /// Time is O(1). Auxiliary space is O(1).
    /// </para>
    /// </summary>
    public int GetMin() => _minStack.Peek();
}
