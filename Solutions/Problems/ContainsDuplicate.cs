namespace Solutions.Problems;

public class ContainsDuplicateSolution
{
    /// <summary>
    /// Compares every pair of elements and returns as soon as a duplicate is found.
    /// <para>
    /// Worst-case time is O(n²). Auxiliary space is O(1).
    /// Here, n is the number of elements.
    /// </para>
    /// </summary>
    public bool ContainsDuplicateBruteForce(int[] nums)
    {
        for (int x = 0; x < nums.Length; x++)
        for (int y = x + 1; y < nums.Length; y++)
            if (nums[x] == nums[y])
                return true;

        return false;
    }

    /// <summary>
    /// Sorts the input array in place and checks adjacent elements for duplicates.
    /// <para>
    /// Worst-case time is O(n log n). Auxiliary space is O(log n) for the sorting stack.
    /// Here, n is the number of elements.
    /// </para>
    /// </summary>
    public bool ContainsDuplicateSorting(int[] nums)
    {
        nums.Sort();

        for (int x = 1; x < nums.Length; x++)
            if (nums[x] == nums[x - 1])
                return true;

        return false;
    }

    /// <summary>
    /// Tracks seen values in a hash set and returns as soon as a value repeats.
    /// <para>
    /// Expected time is O(n). Auxiliary space is O(n).
    /// Here, n is the number of elements.
    /// </para>
    /// </summary>
    public bool ContainsDuplicateHashSet(int[] nums)
    {
        var hashSet = new HashSet<int>();

        foreach (int num in nums)
        {
            if (hashSet.Contains(num))
                return true;
            hashSet.Add(num);
        }

        return false;
    }

    /// <summary>
    /// Builds a hash set from the entire array and compares the number of distinct values
    /// with the input length to detect duplicates.
    /// <para>
    /// Expected time is O(n). Auxiliary space is O(n).
    /// Here, n is the number of elements.
    /// </para>
    /// </summary>
    public bool ContainsDuplicate(int[] nums)
    {
        var hashSet = nums.ToHashSet();
        return hashSet.Count != nums.Length;
    }
}
