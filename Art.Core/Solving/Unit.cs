using Art.Models;

namespace Art.Solving;

/// <summary>
/// A row, a column or a box.
/// </summary>
public record Unit(string Name, Position[] Cells)
{
	const int Size = SudokuGrid.Size;

	public static readonly Unit[] Rows = Create("la ligne", (unit, i) => new(unit, i));
	public static readonly Unit[] Columns = Create("la colonne", (unit, i) => new(i, unit));
	public static readonly Unit[] Boxes = Create("le bloc", (unit, i) => new(unit / 3 * 3 + i / 3, unit % 3 * 3 + i % 3));
	public static readonly Unit[] All = [.. Rows, .. Columns, .. Boxes];

	/// <summary>
	/// The cells of the unit where the digit is a candidate.
	/// </summary>
	public Position[] CellsWith(SudokuGrid grid, int digit) =>
		Cells.Where(cell => grid[cell].Candidates.Contains(digit)).ToArray();

	static Unit[] Create(string name, Func<int, int, Position> cellAt) =>
		Enumerable.Range(0, Size)
			.Select(unit => new Unit($"{name} {unit + 1}", Enumerable.Range(0, Size).Select(i => cellAt(unit, i)).ToArray()))
			.ToArray();
}
