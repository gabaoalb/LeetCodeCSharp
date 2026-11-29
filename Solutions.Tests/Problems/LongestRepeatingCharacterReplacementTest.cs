using Solutions.Problems;

namespace Solutions.Tests.Problems;

public class LongestRepeatingCharacterReplacementTest
{
    public LongestRepeatingCharacterReplacementSolution Solution { get; } = new();

    [Fact]
    public void Case1()
    {
        // Arrange
        string s = "ABAB";
        int k = 2;
        int expected = 4;

        // Act
        int actual = Solution.CharacterReplacementBruteForce(s, k);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Case2()
    {
        // Arrange
        string s = "AABABBA";
        int k = 1;
        int expected = 4;

        // Act
        int actual = Solution.CharacterReplacementBruteForce(s, k);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Case18()
    {
        // Arrange
        string s = "AAAA";
        int k = 0;
        int expected = 4;

        // Act
        int actual = Solution.CharacterReplacementBruteForce(s, k);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Case22()
    {
        // Arrange
        string s = "ABBB";
        int k = 2;
        int expected = 4;

        // Act
        int actual = Solution.CharacterReplacementBruteForce(s, k);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Case31()
    {
        // Arrange
        string s =
            "EOEMQLLQTRQDDCOERARHGAAARRBKCCMFTDAQOLOKARBIJBISTGNKBQGKKTALSQNFSABASNOPBMMGDIOETPTDICRBOMBAAHINTFLH";
        int k = 7;
        int expected = 11;

        // Act
        int actual = Solution.CharacterReplacement(s, k);

        // Assert
        Assert.Equal(expected, actual);
    }
}
