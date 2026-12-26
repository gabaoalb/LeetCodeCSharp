namespace Solutions.Problems;

public class ValidSudokuSolution
{
    /// <summary>
    /// Validates each row, column, and 3×3 box separately using a reusable pattern of hash sets
    /// to detect repeated digits while ignoring empty cells.
    /// <para>
    /// Time is O(1). Auxiliary space is O(1) for a fixed 9×9 board.
    /// For a board of side length n, the analogous approach uses O(n²) expected time and O(n) space.
    /// </para>
    /// </summary>
    public bool IsValidSudokuBruteForce(char[][] board)
    {
        for (int row = 0; row < board.Length; row++)
        {
            HashSet<char> seen = [];
            for (int col = 0; col < board[row].Length; col++)
            {
                if (board[row][col] == '.')
                    continue;
                if (seen.Contains(board[row][col]))
                    return false;
                seen.Add(board[row][col]);
            }
        }

        for (int col = 0; col < board[0].Length; col++)
        {
            HashSet<char> seen = [];
            for (int row = 0; row < board.Length; row++)
            {
                if (board[row][col] == '.')
                    continue;
                if (seen.Contains(board[row][col]))
                    return false;
                seen.Add(board[row][col]);
            }
        }

        for (int square = 0; square < 9; square++)
        {
            HashSet<char> seen = [];
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    int row = square / 3 * 3 + i;
                    int col = square % 3 * 3 + j;
                    if (board[row][col] == '.')
                        continue;
                    if (seen.Contains(board[row][col]))
                        return false;
                    seen.Add(board[row][col]);
                }
            }
        }

        return true;
    }

    /// <summary>
    /// Validates the board in one traversal using hash sets created on demand
    /// for each row, column, and 3×3 box. Rejects repeated digits and ignores empty cells.
    /// <para>
    /// Time is O(1). Auxiliary space is O(1) for a fixed 9×9 board.
    /// For a board of side length n, the analogous approach uses O(n²) expected time and O(n²) space.
    /// </para>
    /// </summary>
    public bool IsValidSudokuHashSet(char[][] board)
    {
        var (rows, columns, quadrants) = (
            new Dictionary<int, HashSet<char>>(),
            new Dictionary<int, HashSet<char>>(),
            new Dictionary<(int, int), HashSet<char>>()
        );

        for (int row = 0; row < board.Length; row++)
        {
            for (int col = 0; col < board[row].Length; col++)
            {
                if (board[row][col] == '.')
                    continue;

                if (!rows.ContainsKey(row))
                    rows[row] = [];
                if (!columns.ContainsKey(col))
                    columns[col] = [];
                if (!quadrants.ContainsKey((row / 3, col / 3)))
                    quadrants[(row / 3, col / 3)] = [];

                if (
                    rows[row].Contains(board[row][col])
                    || columns[col].Contains(board[row][col])
                    || quadrants[(row / 3, col / 3)].Contains(board[row][col])
                )
                    return false;

                rows[row].Add(board[row][col]);
                columns[col].Add(board[row][col]);
                quadrants[(row / 3, col / 3)].Add(board[row][col]);
            }
        }

        return true;
    }

    /// <summary>
    /// Tracks seen digits with one integer bit mask for each row, column, and box.
    /// Tests the digit's bit before setting it in all three masks.
    /// <para>
    /// Time is O(1). Auxiliary space is O(1) for the fixed 9×9 board and 27 integer masks.
    /// </para>
    /// </summary>
    public bool IsValidSudokuBitwise(char[][] board)
    {
        var (rows, columns, quadrants) = (new int[9], new int[9], new int[9]);

        for (int x = 0; x < board.Length; x++)
        {
            for (int y = 0; y < board[0].Length; y++)
            {
                if (board[x][y] == '.')
                    continue;

                int num = board[x][y] - '1';
                int quadrantIndex = x / 3 * 3 + (y / 3);

                if (
                    ((rows[x] >> num) & 1) == 1
                    || ((columns[y] >> num) & 1) == 1
                    || ((quadrants[quadrantIndex] >> num) & 1) == 1
                )
                    return false;

                rows[x] |= 1 << num;
                columns[y] |= 1 << num;
                quadrants[quadrantIndex] |= 1 << num;
            }
        }

        return true;
    }
}
