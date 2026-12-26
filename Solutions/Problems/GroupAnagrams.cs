namespace Solutions.Problems;

public class GroupAnagramsSolution
{
    /// <summary>
    /// Groups anagrams by sorting the characters of each string and using the sorted
    /// representation as a dictionary key.
    /// <para>
    /// Expected time is O(n × k log k). Auxiliary space is O(n × k) for the sorted keys
    /// and grouping structures. Here, n is the number of strings and k is the maximum
    /// string length, assuming k is at least 2.
    /// </para>
    /// </summary>
    public List<List<string>> GroupAnagramsSorting(string[] strs)
    {
        var hashMap = new Dictionary<string, List<string>>();

        foreach (var str in strs)
        {
            var letters = string.Concat(str.OrderBy(s => s));

            if (hashMap.TryGetValue(letters, out var strings))
                strings.Add(str);
            else
                hashMap[letters] = [str];
        }

        return [.. hashMap.Values];
    }

    /// <summary>
    /// Groups anagrams with LINQ by sorting each string's characters to produce a
    /// canonical key and materializing the groups as lists.
    /// <para>
    /// Expected time is O(n × k log k). Auxiliary space is O(n × k) for the sorted keys
    /// and grouping structures. Here, n is the number of strings and k is the maximum
    /// string length, assuming k is at least 2.
    /// </para>
    /// </summary>
    public IList<IList<string>> GroupAnagramsSortLinq(string[] strs) =>
        [
            .. strs.GroupBy(s => new string([.. s.OrderBy(c => c)]))
                .ToDictionary(g => g.Key, g => g.ToList())
                .Values,
        ];

    /// <summary>
    /// Groups anagrams by serializing each string's lowercase letter counts as a
    /// dictionary key.
    /// <para>
    /// Expected time is O(n × (k + 1)). Auxiliary space is O(n) for the keys and
    /// grouping structures, assuming a fixed alphabet of 26 letters and fixed-size integer counts.
    /// Here, n is the number of strings and k is the maximum string length.
    /// </para>
    /// </summary>
    public List<List<string>> GroupAnagramsHashMap(string[] strs)
    {
        var hashMap = new Dictionary<string, List<string>>();

        foreach (var str in strs)
        {
            var count = new int[26];
            foreach (var c in str)
                count[c - 'a']++;

            var key = string.Join(",", count);
            if (hashMap.TryGetValue(key, out var strings))
                strings.Add(str);
            else
                hashMap[key] = [str];
        }

        return [.. hashMap.Values];
    }
}
