namespace Art.Solving;

/// <summary>
/// The zero-based coordinates of a cell.
/// </summary>
public readonly record struct Position(int Row, int Column)
{
	public override string ToString() => $"L{Row + 1}C{Column + 1}";
}
