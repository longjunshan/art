namespace Art.Models;

/// <summary>
/// A puzzle to solve. <c>Values</c> holds the 81 digits row by row, with 0 for the empty cells.
/// </summary>
public record Puzzle(int Id, string Difficulty, string Values);
