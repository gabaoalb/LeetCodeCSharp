using Solutions.Problems;

namespace Solutions.Tests.Problems;

public class ValidPalindromeTest
{
    public ValidPalindromeSolution Solution { get; } = new();

    [Fact]
    public void Case1()
    {
        // Arrange
        string s = "A man, a plan, a canal: Panama";

        // Act
        bool condition = Solution.IsPalindrome(s);

        // Assert
        Assert.True(condition);
    }

    [Fact]
    public void Case2()
    {
        // Arrange
        string s = "race a car";

        // Act
        bool condition = Solution.IsPalindrome(s);

        // Assert
        Assert.False(condition);
    }

    [Fact]
    public void Case3()
    {
        // Arrange
        string s = " ";

        // Act
        bool condition = Solution.IsPalindrome(s);

        // Assert
        Assert.True(condition);
    }
}
