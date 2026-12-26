namespace Solutions.Problems;

public class LongestConsecutiveSequenceSolution
{
    /// <summary>
    /// Builds a hash set and explores consecutive successors starting from every input element.
    /// Repeatedly exploring overlapping sequences can exceed the problem's linear-time requirement.
    /// <para>
    /// Worst-case expected time is O(n²). Auxiliary space is O(n).
    /// Here, n is the number of elements.
    /// </para>
    /// </summary>
    /// <param name="nums">The input array of integers.</param>
    /// <returns>The length of the longest consecutive elements sequence.</returns>
    public int LongestConsecutiveBruteForce(int[] nums)
    {
        HashSet<int> set = [.. nums];
        int maxLength = 0;

        foreach (int number in nums)
        {
            int current = number;
            int length = 1;
            while (set.Contains(current + 1))
            {
                current++;
                length++;
            }
            maxLength = Math.Max(maxLength, length);
        }

        return maxLength;
    }

    /// <summary>
    /// Sorts the input in place, skips duplicate values, and measures runs of consecutive numbers.
    /// Sorting exceeds the problem's linear-time requirement.
    /// <para>
    /// Worst-case time is O(n log n). Auxiliary space is O(log n) for the sorting stack.
    /// Here, n is the number of elements.
    /// </para>
    /// </summary>
    /// <param name="nums">The input array of integers.</param>
    /// <returns>The length of the longest consecutive elements sequence.</returns>
    public int LongestConsecutiveSorting(int[] nums)
    {
        if (nums.Length == 0)
            return 0;

        Array.Sort(nums);
        int maxLength = 1;
        int currentLength = 1;

        for (int i = 1; i < nums.Length; i++)
        {
            if (nums[i] == nums[i - 1])
                continue;
            if (nums[i] == nums[i - 1] + 1)
            {
                currentLength++;
            }
            else
            {
                maxLength = Math.Max(maxLength, currentLength);
                currentLength = 1;
            }
        }

        return Math.Max(maxLength, currentLength);
    }

    /// <summary>
    /// Builds a hash set and starts scanning a consecutive run only when its predecessor is absent.
    /// Each distinct value belongs to exactly one such run.
    /// <para>
    /// Expected time is O(n). Auxiliary space is O(n).
    /// Here, n is the number of elements.
    /// </para>
    /// </summary>
    /// <param name="nums">The input array of integers.</param>
    /// <returns>The length of the longest consecutive elements sequence.</returns>
    public int LongestConsecutiveHashSet(int[] nums)
    {
        HashSet<int> set = [.. nums];
        int maxLength = 0;

        foreach (int number in set)
        {
            if (set.Contains(number - 1))
                continue;
            int current = number;
            int length = 1;
            while (set.Contains(current + 1))
            {
                current++;
                length++;
            }
            maxLength = Math.Max(maxLength, length);
        }

        return maxLength;
    }

    /// <summary>
    /// Processes each distinct value once, merging adjacent consecutive runs using their lengths
    /// and updating the dictionary entries at the merged run's boundaries.
    /// <para>
    /// Expected time is O(n). Auxiliary space is O(n).
    /// Here, n is the number of elements.
    /// </para>
    /// </summary>
    /// <param name="nums">The input array of integers.</param>
    /// <returns>The length of the longest consecutive elements sequence.</returns>
    public int LongestConsecutiveHashMap(int[] nums)
    {
        Dictionary<int, int> map = [];
        int maxLength = 0;

        foreach (int number in nums)
        {
            if (map.ContainsKey(number))
                continue;

            int leftLength = map.GetValueOrDefault(number - 1, 0);
            int rightLength = map.GetValueOrDefault(number + 1, 0);
            int currentLength = leftLength + rightLength + 1;

            map[number] = currentLength;
            maxLength = Math.Max(maxLength, currentLength);

            if (leftLength > 0)
                map[number - leftLength] = currentLength;
            if (rightLength > 0)
                map[number + rightLength] = currentLength;
        }

        return maxLength;
    }
}
