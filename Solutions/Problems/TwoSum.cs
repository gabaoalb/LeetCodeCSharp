namespace Solutions.Problems;

public class TwoSumSolution
{
    /// <summary>
    /// Finds two distinct indices by checking every pair until their sum equals the target.
    /// <para>
    /// Worst-case time is O(n²). Auxiliary space is O(1).
    /// Here, n is the number of elements.
    /// </para>
    /// </summary>
    public int[] TwoSumBruteForce(int[] nums, int target)
    {
        for (int x = 0; x < nums.Length; x++)
        for (int y = x + 1; y < nums.Length; y++)
            if (nums[x] + nums[y] == target)
                return [x, y];

        return [];
    }

    /// <summary>
    /// Sorts values together with their original indices and uses two pointers to find
    /// a pair whose sum equals the target.
    /// <para>
    /// Time is O(n log n). Auxiliary space is O(n) for the sorted value-index pairs.
    /// Here, n is the number of elements.
    /// </para>
    /// </summary>
    public int[] TwoSumSorting(int[] nums, int target)
    {
        var sorted = nums.Select((num, index) => (num, index)).OrderBy(x => x.num).ToArray();
        (int left, int right) = (0, sorted.Length - 1);

        while (left < right)
        {
            int sum = sorted[left].num + sorted[right].num;
            if (sum == target)
                return [sorted[left].index, sorted[right].index];
            else if (sum < target)
                left++;
            else
                right--;
        }

        return [];
    }

    /// <summary>
    /// Builds a dictionary mapping each value to its last index, then searches for each
    /// value's complement at a distinct index.
    /// <para>
    /// Expected time is O(n). Auxiliary space is O(n).
    /// Here, n is the number of elements.
    /// </para>
    /// </summary>
    public int[] TwoSumHashMapTwoPass(int[] nums, int target)
    {
        Dictionary<int, int> hashMap = [];

        // hashMap = nums.Select((value, index) => (value, index)).ToDictionary(x => x.value, x => x.index);
        for (int index = 0; index < nums.Length; index++)
            hashMap[nums[index]] = index;

        for (int index = 0; index < nums.Length; index++)
        {
            int diff = target - nums[index];
            if (hashMap.TryGetValue(diff, out int value) && value != index)
                return [index, value];
        }

        return [];
    }

    /// <summary>
    /// Finds a pair in one pass by looking up each value's complement in a dictionary
    /// of previously visited values before storing the current index.
    /// <para>
    /// Expected time is O(n). Auxiliary space is O(n).
    /// Here, n is the number of elements.
    /// </para>
    /// </summary>
    public int[] TwoSumHashMapOnePass(int[] nums, int target)
    {
        Dictionary<int, int> hashMap = [];

        for (int index = 0; index < nums.Length; index++)
        {
            int diff = target - nums[index];
            if (hashMap.TryGetValue(diff, out int value))
                return [value, index];
            hashMap[nums[index]] = index;
        }

        return [];
    }
}
