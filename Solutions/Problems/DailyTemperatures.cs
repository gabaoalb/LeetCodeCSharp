namespace Solutions.Problems;

public class DailyTemperaturesSolution
{
    /// <summary>
    /// Finds the waiting time for each day by scanning subsequent days until a strictly
    /// warmer temperature is found.
    /// <para>
    /// Worst-case time is O(n²). Auxiliary space is O(1), excluding the output array.
    /// Here, n is the number of days.
    /// </para>
    /// </summary>
    /// <param name="temperatures">Array of daily temperatures.</param>
    /// <returns>Array indicating the number of days until a warmer temperature.</returns>
    public int[] DailyTemperaturesBruteForce(int[] temperatures)
    {
        int[] result = new int[temperatures.Length];
        for (int i = 0; i < temperatures.Length; i++)
        for (int j = i + 1; j < temperatures.Length; j++)
            if (temperatures[j] > temperatures[i])
            {
                result[i] = j - i;
                break;
            }

        return result;
    }

    /// <summary>
    /// Finds the next warmer day with a monotonic stack of indices whose temperatures
    /// are nonincreasing. Resolves pending indices when a warmer temperature is encountered.
    /// <para>
    /// Time is O(n) because each index enters and leaves the stack at most once.
    /// Auxiliary space is O(n). Here, n is the number of days.
    /// </para>
    /// </summary>
    /// <param name="temperatures">Array of daily temperatures.</param>
    /// <returns>Array indicating the number of days until a warmer temperature.</returns>
    public int[] DailyTemperaturesStack(int[] temperatures)
    {
        int[] result = new int[temperatures.Length];
        Stack<int> stack = [];

        for (int i = 0; i < temperatures.Length; i++)
        {
            while (stack.Count > 0 && temperatures[i] > temperatures[stack.Peek()])
            {
                int index = stack.Pop();
                result[index] = i - index;
            }
            stack.Push(i);
        }

        return result;
    }

    /// <summary>
    /// Scans days backward and uses previously computed waiting times to skip days
    /// that cannot be warmer than the current temperature.
    /// <para>
    /// Time is O(n) amortized because jumps bypass indices eliminated from the implicit monotonic stack.
    /// Auxiliary space is O(1), excluding the output array. Here, n is the number of days.
    /// </para>
    /// </summary>
    /// <param name="temperatures">Array of daily temperatures.</param>
    /// <returns>Array indicating the number of days until a warmer temperature.</returns>
    public int[] DailyTemperatures(int[] temperatures)
    {
        int len = temperatures.Length;
        int[] result = new int[temperatures.Length];

        for (int i = len - 2; i >= 0; i--)
        {
            int j = i + 1;
            while (j < len && temperatures[j] <= temperatures[i])
            {
                if (result[j] == 0)
                    break;

                j += result[j];
            }

            if (j < len && temperatures[j] > temperatures[i])
                result[i] = j - i;
        }

        return result;
    }
}
