using Art.Models;

namespace Art.Solving.Techniques;

/// <summary>
/// Two rows (or columns) with two places for a digit, connected by a column (or a row).
/// </summary>
public class Skyscraper() : Chain("Skyscraper", TechniqueLevel.Patterns, 4, 4)
{
	protected override bool HasShape(SudokuGrid grid, Candidate[] chain) => IsSkyscraper(grid, chain);

	public static bool IsSkyscraper(SudokuGrid grid, Candidate[] chain) =>
		HasSingleDigit(chain)
		&& ((AreBothStrongIn(Unit.Rows, grid, chain) && chain[1].Position.Column == chain[2].Position.Column)
			|| (AreBothStrongIn(Unit.Columns, grid, chain) && chain[1].Position.Row == chain[2].Position.Row));

	static bool AreBothStrongIn(Unit[] units, SudokuGrid grid, Candidate[] chain) =>
		AreStronglyLinkedIn(units, grid, chain[0], chain[1]) && AreStronglyLinkedIn(units, grid, chain[2], chain[3]);
}
