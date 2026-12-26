namespace Solutions.Problems;

public class TopKFrequentElementsSolution
{
    /// <summary>
    /// Counts occurrences and orders distinct values by decreasing frequency using LINQ.
    /// Takes the first k values from the ordered sequence.
    /// <para>
    /// Expected time is O(n + d log d) as a sorting-based upper bound. Auxiliary space is O(d).
    /// Here, n is the number of elements and d is the number of distinct values.
    /// </para>
    /// </summary>
    /// <param name="nums">The array of integers.</param>
    /// <param name="k">The number of top frequent elements to return.</param>
    /// <returns>An array of the k most frequent elements.</returns>
    public int[] TopKFrequentSorting(int[] nums, int k) =>
        [.. nums.CountBy(n => n).OrderByDescending(g => g.Value).Take(k).Select(g => g.Key)];

    /// <summary>
    /// Counts occurrences and maintains a min-heap of at most k selected values, removing
    /// the least frequent candidate whenever the heap exceeds k elements.
    /// <para>
    /// Expected time is O(n + d log(k + 1)). Auxiliary space is O(d + k).
    /// Here, n is the number of elements, d is the number of distinct values, and k is the requested count.
    /// </para>
    /// </summary>
    /// <param name="nums">The array of integers.</param>
    /// <param name="k">The number of top frequent elements to return.</param>
    /// <returns>An array of the k most frequent elements.</returns>
    public int[] TopKFrequentMinHeap(int[] nums, int k)
    {
        var freq = nums.CountBy(n => n).ToDictionary(g => g.Key, g => g.Value);

        var pq = new PriorityQueue<int, int>();
        foreach (var kv in freq)
        {
            pq.Enqueue(kv.Key, kv.Value);
            if (pq.Count > k)
                pq.Dequeue();
        }

        var result = new int[k];
        for (int i = 0; i < k; i++)
            result[i] = pq.Dequeue();

        return result;
    }

    /// <summary>
    /// Counts occurrences and groups distinct values into buckets indexed by frequency.
    /// Traverses the buckets from highest to lowest frequency until k values are selected.
    /// <para>
    /// Expected time is O(n). Auxiliary space is O(n).
    /// Here, n is the number of elements.
    /// </para>
    /// </summary>
    /// <param name="nums">The array of integers.</param>
    /// <param name="k">The number of top frequent elements to return.</param>
    /// <returns>An array of the k most frequent elements.</returns>
    public int[] TopKFrequentBucket(int[] nums, int k)
    {
        var freq = nums.CountBy(n => n).ToDictionary(g => g.Key, g => g.Value);

        List<int>[] buckets =
        [
            .. Enumerable.Range(0, nums.Length + 1).Select(_ => new List<int>()),
        ];

        foreach (var kv in freq)
            buckets[kv.Value].Add(kv.Key);

        return [.. buckets.Reverse().SelectMany(b => b).Take(k)];
    }
}
