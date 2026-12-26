namespace Solutions.Problems;

public class ValidAnagramSolution
{
    /// <summary>
    /// Checks whether two strings are anagrams by sorting their characters and comparing
    /// the resulting strings after checking their lengths.
    /// <para>
    /// Time is O(n log n). Auxiliary space is O(n) for sorting and the sorted strings.
    /// Here, n is the common string length.
    /// </para>
    /// </summary>
    public bool IsAnagramSorting(string s, string t)
    {
        if (s.Length != t.Length)
            return false;

        string sortedS = string.Concat(s.OrderBy(s => s));
        string sortedT = string.Concat(t.OrderBy(t => t));

        return sortedS == sortedT;
    }

    /// <summary>
    /// Checks whether two strings are anagrams by incrementing counts for the first string
    /// and decrementing counts for the second. All counts must be zero.
    /// <para>
    /// Expected time is O(n). Auxiliary space is O(min(n, k)).
    /// Here, n is the common string length and k is the alphabet size.
    /// </para>
    /// </summary>
    public bool IsAnagramHashMap(string s, string t)
    {
        if (s.Length != t.Length)
            return false;

        var hashMap = new Dictionary<char, int>();

        for (int index = 0; index < s.Length; index++)
        {
            hashMap[s[index]] = hashMap.GetValueOrDefault(s[index], 0) + 1;
            hashMap[t[index]] = hashMap.GetValueOrDefault(t[index], 0) - 1;
        }

        return !hashMap.Values.Any(v => v != 0);
    }

    /// <summary>
    /// Checks whether two strings are anagrams by balancing their character counts
    /// in a fixed-size array indexed by lowercase English letters.
    /// <para>
    /// Time is O(n). Auxiliary space is O(1) for the 26 counters.
    /// Here, n is the common string length.
    /// </para>
    /// </summary>
    public bool IsAnagramHashTable(string s, string t)
    {
        if (s.Length != t.Length)
            return false;

        var hashTable = new int[26];

        for (int i = 0; i < s.Length; i++)
        {
            hashTable[s[i] - 'a']++;
            hashTable[t[i] - 'a']--;
        }

        return hashTable.All(count => count == 0);
    }
}
