using Solutions.Problems;

namespace Solutions.Tests.Problems;

public class CarFleetTest
{
    public CarFleetSolution Solution { get; } = new();

    [Fact]
    public void Case1()
    {
        // Arrange
        int[] positions = [10, 8, 0, 5, 3];
        int[] speed = [2, 4, 1, 1, 3];
        int target = 12;
        int expected = 3;

        // Act
        int actual = Solution.CarFleetGreedy(target, positions, speed);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Case2()
    {
        // Arrange
        int[] positions = [3];
        int[] speed = [3];
        int target = 10;
        int expected = 1;

        // Act
        int actual = Solution.CarFleetGreedy(target, positions, speed);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Case3()
    {
        // Arrange
        int[] positions = [0, 2, 4];
        int[] speed = [4, 2, 1];
        int target = 100;
        int expected = 1;

        // Act
        int actual = Solution.CarFleetGreedy(target, positions, speed);

        // Assert
        Assert.Equal(expected, actual);
    }
}
