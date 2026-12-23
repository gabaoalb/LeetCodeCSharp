namespace Solutions.Problems;

public class EncodeAndDecodeStringsSolution
{
    /// <summary>
    /// Encodes each string as its character count, a slash, and its original content,
    /// then concatenates the encoded items with LINQ.
    /// <para>
    /// Time is O(n). Auxiliary space is O(n) for intermediate strings and concatenation.
    /// Here, n is the length of the encoded string.
    /// </para>
    /// </summary>
    public string Encode(IList<string> strs) =>
        string.Join("", strs.Select(s => $"{s.Length}/{s}"));

    /// <summary>
    /// Decodes the length-prefixed format by reading each numeric prefix up to its slash,
    /// extracting exactly that many characters, and advancing to the next prefix.
    /// <para>
    /// Time is O(n). Auxiliary space is O(1) excluding the returned list and strings,
    /// because the temporary numeric prefix has bounded length for 32-bit string lengths.
    /// Here, n is the length of the encoded string.
    /// </para>
    /// </summary>
    public IList<string> Decode(string s)
    {
        var result = new List<string>();
        int i = 0;
        while (i < s.Length)
        {
            int slashIndex = s.IndexOf('/', i);
            if (slashIndex == -1)
                break;

            int length = int.Parse(s[i..slashIndex]);
            i = slashIndex + 1;

            string str = s.Substring(i, length);
            result.Add(str);
            i += length;
        }

        return result;
    }
}
