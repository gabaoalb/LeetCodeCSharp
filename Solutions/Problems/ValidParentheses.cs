namespace Solutions.Problems;

public class ValidParenthesesSolution
{
    /// <summary>
    /// Checks whether brackets are balanced by repeatedly removing adjacent matching pairs.
    /// Returns true when the entire string can be reduced to an empty string.
    /// <para>
    /// Worst-case time is O(n²). Auxiliary space is O(n) for intermediate strings.
    /// Here, n is the number of characters.
    /// </para>
    /// </summary>
    /// <param name="s">Input string containing parentheses</param>
    /// <returns>True if the parentheses are valid, otherwise false</returns>
    public bool IsValidBruteForce(string s)
    {
        while (s.Contains("()") || s.Contains("[]") || s.Contains("{}"))
            s = s.Replace("()", "").Replace("[]", "").Replace("{}", "");

        return s.Length == 0;
    }

    /// <summary>
    /// Checks whether brackets are balanced by pushing opening brackets onto a stack
    /// and matching each closing bracket against the most recent unmatched opening bracket.
    /// <para>
    /// Time is O(n). Auxiliary space is O(n).
    /// Here, n is the number of characters.
    /// </para>
    /// </summary>
    /// <param name="s">Input string containing parentheses</param>
    /// <returns>True if the parentheses are valid, otherwise false</returns>
    public bool IsValid(string s)
    {
        var stack = new Stack<char>();

        foreach (char c in s)
        {
            if (c is '(' || c is '[' || c is '{')
                stack.Push(c);
            else
            {
                if (stack.Count == 0)
                    return false;

                char before = stack.Pop();
                if (c is ')' && before != '(')
                    return false;
                if (c is ']' && before != '[')
                    return false;
                if (c is '}' && before != '{')
                    return false;
            }
        }
        return stack.Count == 0;
    }
}
