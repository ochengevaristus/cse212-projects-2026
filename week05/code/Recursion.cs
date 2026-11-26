
using System.Collections;

public static class Recursion
{
    /// <summary>
    /// Problem 1: Recursive Squares Sum
    /// </summary>
    public static int SumSquaresRecursive(int n)
    {
        // Base case
        if (n <= 0)
            return 0;

        // Recursive case
        return (n * n) + SumSquaresRecursive(n - 1);
    }

    /// <summary>
    /// Problem 2: Permutations Choose
    /// </summary>
    public static void PermutationsChoose(List<string> results, string letters, int size, string word = "")
    {
        // Base case: We have created a word of the required length.
        if (word.Length == size)
        {
            results.Add(word);
            return;
        }

        // Try each remaining letter.
        for (int i = 0; i < letters.Length; i++)
        {
            // Select a letter and remove it from the remaining letters.
            string newWord = word + letters[i];
            string remainingLetters = letters.Remove(i, 1);

            // Recursively create the remaining permutations.
            PermutationsChoose(results, remainingLetters, size, newWord);
        }
    }

    /// <summary>
    /// Problem 3: Climbing Stairs
    /// </summary>
    public static decimal CountWaysToClimb(int s, Dictionary<int, decimal>? remember = null)
    {
        // Base cases
        if (s <= 0)
            return 0;

        if (s == 1)
            return 1;

        if (s == 2)
            return 2;

        if (s == 3)
            return 4;

        // Initialize the dictionary if it has not been provided.
        remember ??= new Dictionary<int, decimal>();

        // Check whether we have already calculated this result.
        if (remember.TryGetValue(s, out decimal savedResult))
            return savedResult;

        // Recursive case: Calculate the three possible ways forward.
        decimal ways =
            CountWaysToClimb(s - 1, remember) +
            CountWaysToClimb(s - 2, remember) +
            CountWaysToClimb(s - 3, remember);

        // Save the result to avoid calculating it again.
        remember[s] = ways;

        return ways;
    }

    /// <summary>
    /// Problem 4: Wildcard Binary Patterns
    /// </summary>
    public static void WildcardBinary(string pattern, List<string> results)
    {
        // Find the first wildcard.
        int wildcardIndex = pattern.IndexOf('*');

        // Base case: There are no more wildcards.
        if (wildcardIndex == -1)
        {
            results.Add(pattern);
            return;
        }

        // Replace the first wildcard with 0.
        string zeroPattern =
            pattern[..wildcardIndex] +
            "0" +
            pattern[(wildcardIndex + 1)..];

        WildcardBinary(zeroPattern, results);

        // Replace the first wildcard with 1.
        string onePattern =
            pattern[..wildcardIndex] +
            "1" +
            pattern[(wildcardIndex + 1)..];

        WildcardBinary(onePattern, results);
    }

    /// <summary>
    /// Problem 5: Maze
    /// </summary>
    public static void SolveMaze(List<string> results, Maze maze, int x = 0, int y = 0, List<ValueTuple<int, int>>? currPath = null)
    {
        // Initialize the current path if this is the first call.
        if (currPath == null)
        {
            currPath = new List<ValueTuple<int, int>>();
        }

        // Check whether this is a valid position.
        if (!maze.IsValidMove(currPath, x, y))
        {
            return;
        }

        // Add the current position to the path.
        currPath.Add((x, y));

        // Check whether we have reached the end.
        if (maze.IsEnd(x, y))
        {
            results.Add(currPath.AsString());

            // Backtrack before returning.
            currPath.RemoveAt(currPath.Count - 1);
            return;
        }

        // Try moving right.
        SolveMaze(results, maze, x + 1, y, currPath);

        // Try moving down.
        SolveMaze(results, maze, x, y + 1, currPath);

        // Try moving left.
        SolveMaze(results, maze, x - 1, y, currPath);

        // Try moving up.
        SolveMaze(results, maze, x, y - 1, currPath);

        // Backtrack: Remove the current position before returning.
        currPath.RemoveAt(currPath.Count - 1);
    }
}
