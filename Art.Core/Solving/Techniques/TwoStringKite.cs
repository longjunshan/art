using Art.Models;

namespace Art.Solving.Techniques;

/// <summary>
/// A row and a column with two places for a digit, connected by a box.
/// </summary>
public class TwoStringKite() : Chain("2-String Kite", TechniqueLevel.Patterns, 4, 4)
{
	protected override bool HasShape(SudokuGrid grid, Candidate[] chain) => IsTwoStringKite(grid, chain);

	public static bool IsTwoStringKite(SudokuGrid grid, Candidate[] chain) =>
		HasSingleDigit(chain)
		&& !Skyscraper.IsSkyscraper(grid, chain)
		&& (AreStrongIn(Unit.Rows, Unit.Columns, grid, chain) || AreStrongIn(Unit.Columns, Unit.Rows, grid, chain));

	static bool AreStrongIn(Unit[] firstUnits, Unit[] secondUnits, SudokuGrid grid, Candidate[] chain) =>
		AreStronglyLinkedIn(firstUnits, grid, chain[0], chain[1]) && AreStronglyLinkedIn(secondUnits, grid, chain[2], chain[3]);
}
