using Solutions.Problems;

namespace Solutions.Tests.Problems;

public class LongestSubstringWithoutRepeatingCharactersTest
{
    private readonly LongestSubstringWithoutRepeatingCharactersSolution Solution = new();

    [Fact]
    public void Case1()
    {
        // Arrange
        string s = "abcabcbb";
        int expected = 3;

        // Act
        int actual = Solution.LengthOfLongestSubstringDynamicProgramming(s);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Case2()
    {
        // Arrange
        string s = "bbbbb";
        int expected = 1;

        // Act
        int actual = Solution.LengthOfLongestSubstringDynamicProgramming(s);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Case3()
    {
        // Arrange
        string s = "pwwkew";
        int expected = 3;

        // Act
        int actual = Solution.LengthOfLongestSubstringDynamicProgramming(s);

        // Assert
        Assert.Equal(expected, actual);
    }
}
