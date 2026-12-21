namespace Solutions.Problems;

public class BinarySearchSolution
{
    /// <summary>
    /// Searches a sorted array by recursively halving the interval until the target is found
    /// or the interval becomes empty. Returns -1 if the target is absent.
    /// <para>
    /// Time is O(log n). Auxiliary space is O(log n) for the recursion stack.
    /// Here, n is the number of elements.
    /// </para>
    /// </summary>
    public int SearchRecursive(int[] nums, int target)
    {
        return Helper(0, nums.Length - 1, nums, target);
    }

    private int Helper(int left, int right, int[] nums, int target)
    {
        if (left > right)
            return -1;

        int middle = ((right - left) / 2) + left;

        return nums[middle].CompareTo(target) switch
        {
            < 0 => Helper(middle + 1, right, nums, target),
            > 0 => Helper(left, middle - 1, nums, target),
            0 => middle,
        };
    }

    /// <summary>
    /// Searches a sorted array by iteratively narrowing an inclusive interval based on
    /// the middle element. Returns -1 if the target is absent.
    /// <para>
    /// Time is O(log n). Auxiliary space is O(1).
    /// Here, n is the number of elements.
    /// </para>
    /// </summary>
    public int SearchIterative(int[] nums, int target)
    {
        (int left, int right) = (0, nums.Length - 1);

        while (left <= right)
        {
            int middle = ((right - left) / 2) + left;

            switch (nums[middle].CompareTo(target))
            {
                case < 0:
                    left = middle + 1;
                    break;
                case > 0:
                    right = middle - 1;
                    break;
                case 0:
                    return middle;
            }
        }

        return -1;
    }

    /// <summary>
    /// Finds the upper bound, the first position whose element is greater than the target,
    /// and checks the preceding position. Returns the last occurrence of the target or -1 if absent.
    /// <para>
    /// Time is O(log n). Auxiliary space is O(1).
    /// Here, n is the number of elements.
    /// </para>
    /// </summary>
    public int SearchUpperBound(int[] nums, int target)
    {
        (int left, int right) = (0, nums.Length);

        while (left < right)
        {
            int middle = ((right - left) / 2) + left;

            if (nums[middle] > target)
                right = middle;
            else
                left = middle + 1;
        }

        if (left > 0 && nums[left - 1] == target)
            return left - 1;

        return -1;
    }

    /// <summary>
    /// Finds the lower bound, the first position whose element is greater than or equal
    /// to the target. Returns the first occurrence of the target or -1 if absent.
    /// <para>
    /// Time is O(log n). Auxiliary space is O(1).
    /// Here, n is the number of elements.
    /// </para>
    /// </summary>
    public int SearchLowerBound(int[] nums, int target)
    {
        (int left, int right) = (0, nums.Length);

        while (left < right)
        {
            int middle = ((right - left) / 2) + left;

            if (nums[middle] >= target)
                right = middle;
            else
                left = middle + 1;
        }

        if (left < nums.Length && nums[left] == target)
            return left;

        return -1;
    }
}
