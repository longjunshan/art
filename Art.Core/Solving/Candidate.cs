namespace Art.Solving;

/// <summary>
/// A digit that may go in a cell.
/// </summary>
public readonly record struct Candidate(Position Position, int Digit);
