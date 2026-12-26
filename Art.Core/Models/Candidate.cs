namespace Art.Models;

/// <summary>
/// A digit that may go in a cell.
/// </summary>
public readonly record struct Candidate(Position Position, int Digit);
