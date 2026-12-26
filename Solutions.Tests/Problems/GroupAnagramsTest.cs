using Solutions.Problems;

namespace Solutions.Tests.Problems;

public class GroupAnagramsTest
{
    public GroupAnagramsSolution Solution { get; } = new();

    [Fact]
    public void Case1()
    {
        // Arrange
        var input = new[] { "eat", "tea", "tan", "ate", "nat", "bat" };
        var expected = new List<List<string>>
        {
            new() { "bat" },
            new() { "nat", "tan" },
            new() { "ate", "eat", "tea" },
        };

        // Act
        var actual = Solution.GroupAnagramsHashMap(input);

        // Assert
        Assert.Equal(expected.Count, actual.Count);
        foreach (var group in expected)
            Assert.Contains(actual, r => r.Count == group.Count && r.All(group.Contains));
    }

    [Fact]
    public void Case2()
    {
        // Arrange
        var input = new[] { "" };
        var expected = new List<List<string>> { new() { "" } };

        // Act
        var actual = Solution.GroupAnagramsHashMap(input);

        // Assert
        Assert.Equal(expected.Count, actual.Count);
        foreach (var group in expected)
            Assert.Contains(actual, r => r.Count == group.Count && r.All(group.Contains));
    }

    [Fact]
    public void Case3()
    {
        // Arrange
        var input = new[] { "a" };
        var expected = new List<List<string>> { new() { "a" } };

        // Act
        var actual = Solution.GroupAnagramsHashMap(input);

        // Assert
        Assert.Equal(expected.Count, actual.Count);
        foreach (var group in expected)
            Assert.Contains(actual, r => r.Count == group.Count && r.All(group.Contains));
    }
}
