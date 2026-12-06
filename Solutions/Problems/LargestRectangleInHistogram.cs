namespace Solutions.Problems;

public class LargestRectangleInHistogramSolution
{
    /// <summary>
    /// Finds the largest rectangle area by checking every contiguous range of bars.
    /// Tracks the minimum height as each range extends to the right.
    /// <para>
    /// Time is O(n²). Auxiliary space is O(1).
    /// Here, n is the number of bars.
    /// </para>
    /// </summary>
    public int LargestRectangleAreaBruteForce(int[] heights)
    {
        int maxArea = 0;
        for (int i = 0; i < heights.Length; i++)
        {
            int minHeight = heights[i];
            for (int j = i; j < heights.Length; j++)
            {
                minHeight = Math.Min(minHeight, heights[j]);
                maxArea = Math.Max(maxArea, minHeight * (j - i + 1));
            }
        }

        return maxArea;
    }

    /// <summary>
    /// Finds the largest rectangle area by treating each bar as the limiting height.
    /// Expands in both directions across bars of equal or greater height.
    /// <para>
    /// Worst-case time is O(n²). Auxiliary space is O(1).
    /// Here, n is the number of bars.
    /// </para>
    /// </summary>
    public int LargestRectangleExpands(int[] heights)
    {
        int maxArea = 0;
        for (int i = 0; i < heights.Length; i++)
        {
            int left = i - 1;
            while (left >= 0 && heights[left] >= heights[i])
                left--;

            int right = i + 1;
            while (right < heights.Length && heights[right] >= heights[i])
                right++;

            maxArea = Math.Max(maxArea, heights[i] * (right - left - 1));
        }

        return maxArea;
    }

    /// <summary>
    /// Finds the largest rectangle area using a stack of indices with nondecreasing heights.
    /// Computes areas when a shorter bar closes a rectangle and processes the remaining
    /// indices at the end of the histogram.
    /// <para>
    /// Time is O(n) because each index is pushed and popped once. Auxiliary space is O(n).
    /// Here, n is the number of bars.
    /// </para>
    /// </summary>
    public int LargestRectangleArea(int[] heights)
    {
        Stack<int> stack = [];
        int maxArea = 0;

        for (int i = 0; i < heights.Length; i++)
        {
            while (stack.Count > 0 && heights[i] < heights[stack.Peek()])
            {
                int height = heights[stack.Pop()];
                int width = stack.Count == 0 ? i : i - stack.Peek() - 1;
                maxArea = Math.Max(width * height, maxArea);
            }
            stack.Push(i);
        }

        while (stack.Count > 0)
        {
            int height = heights[stack.Pop()];
            int width = stack.Count == 0 ? heights.Length : heights.Length - stack.Peek() - 1;
            maxArea = Math.Max(width * height, maxArea);
        }

        return maxArea;
    }
}
