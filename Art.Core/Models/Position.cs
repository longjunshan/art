namespace Art.Models;

/// <summary>
/// The zero-based coordinates of a cell.
/// </summary>
public readonly record struct Position(int Row, int Column)
{
	/// <summary>
	/// Every position of the grid, row by row.
	/// </summary>
	public static Position[] All { get; } =
		[.. Enumerable.Range(0, SudokuGrid.CellCount).Select(index => new Position(index / SudokuGrid.Size, index % SudokuGrid.Size))];

	static readonly Position[][] PeersByIndex =
		[.. All.Select(position => All.Where(other => other != position && other.SharesUnitWith(position)).ToArray())];

	public int Index => Row * SudokuGrid.Size + Column;

	public int Box => Row / 3 * 3 + Column / 3;

	/// <summary>
	/// The other cells of the same row, column and box.
	/// </summary>
	public Position[] Peers => PeersByIndex[Index];

	public bool SharesUnitWith(Position other) =>
		Row == other.Row || Column == other.Column || Box == other.Box;

	public override string ToString() => $"L{Row + 1}C{Column + 1}";
}
