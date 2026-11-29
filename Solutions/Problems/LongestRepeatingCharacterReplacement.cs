namespace Solutions.Problems;

public class LongestRepeatingCharacterReplacementSolution
{
    /// <summary>
    /// Finds the longest substring that can be made uniform with at most k replacements.
    /// Extends a window from each starting position and scans its character frequencies
    /// to find how many replacements are needed. Stops extending when that count exceeds k.
    /// <para>
    /// Worst-case time is O(n² × d) under expected constant-time dictionary operations.
    /// Auxiliary space is O(d). Here, n is the input length and d is the number of distinct characters.
    /// </para>
    /// </summary>
    public int CharacterReplacementBruteForce(string s, int k)
    {
        int result = 0;

        for (int i = 0; i < s.Length; i++)
        {
            Dictionary<char, int> hashSet = [];
            for (int j = i; j < s.Length; j++)
            {
                if (hashSet.TryGetValue(s[j], out int value))
                    hashSet[s[j]] = ++value;
                else
                    hashSet[s[j]] = 1;

                if (j - i + 1 - hashSet.Values.Max() > k)
                    break;

                result = Math.Max(result, j - i + 1);
            }
        }

        return result;
    }

    /// <summary>
    /// Finds the longest substring that can be made uniform with at most k replacements.
    /// For each distinct target character, slides a window containing at most k mismatches.
    /// <para>
    /// Expected time is O(n × d). Auxiliary space is O(d).
    /// Here, n is the input length and d is the number of distinct characters.
    /// </para>
    /// </summary>
    public int CharacterReplacementHashSet(string s, int k)
    {
        int result = 0;
        var hashSet = new HashSet<char>(s);

        foreach (var c in hashSet)
        {
            int left = 0;
            int count = 0;
            for (int right = 0; right < s.Length; right++)
            {
                if (s[right] != c)
                    count++;

                while (count > k)
                {
                    if (s[left] != c)
                        count--;
                    left++;
                }

                result = Math.Max(result, right - left + 1);
            }
        }

        return result;
    }

    /// <summary>
    /// Finds the longest substring that can be made uniform with at most k replacements in one pass.
    /// Tracks character frequencies in a sliding window and uses the highest frequency observed
    /// so far to bound its length, even after that frequency drops in the current window.
    /// <para>
    /// Expected time is O(n). Auxiliary space is O(d).
    /// Here, n is the input length and d is the number of distinct characters.
    /// </para>
    /// </summary>
    public int CharacterReplacement(string s, int k)
    {
        int left = 0;
        int maxOccur = 0;
        int result = 0;
        Dictionary<char, int> freq = [];

        for (int right = 0; right < s.Length; right++)
        {
            if (freq.TryGetValue(s[right], out var rightOccur))
                freq[s[right]] = ++rightOccur;
            else
                freq.Add(s[right], 1);

            maxOccur = Math.Max(maxOccur, freq[s[right]]);

            while ((right - left + 1 - maxOccur) > k)
            {
                int leftOccur = freq[s[left]] - 1;
                if (leftOccur == 0)
                    freq.Remove(s[left]);
                else
                    freq[s[left]] = leftOccur;

                left++;
            }

            result = Math.Max(result, right - left + 1);
        }

        return result;
    }
}
