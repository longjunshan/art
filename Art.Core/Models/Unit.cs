namespace Art.Models;

/// <summary>
/// A row, a column or a box.
/// </summary>
public record Unit(string Name, int Number, Position[] Cells)
{
	public static Unit[] Rows { get; } = Create("la ligne", position => position.Row);
	public static Unit[] Columns { get; } = Create("la colonne", position => position.Column);
	public static Unit[] Boxes { get; } = Create("le bloc", position => position.Box);
	public static Unit[] All { get; } = [.. Rows, .. Columns, .. Boxes];

	/// <summary>
	/// The cells of the unit where the digit is a candidate.
	/// </summary>
	public Position[] CellsWith(SudokuGrid grid, int digit) =>
		[.. Cells.Where(cell => grid[cell].Candidates.Contains(digit))];

	static Unit[] Create(string kind, Func<Position, int> indexOf) =>
		[.. Position.All
			.GroupBy(indexOf)
			.Select(cells => new Unit($"{kind} {cells.Key + 1}", cells.Key + 1, [.. cells]))];
}
