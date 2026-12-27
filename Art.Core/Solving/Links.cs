using Art.Models;

namespace Art.Solving;

/// <summary>
/// The links between candidates, from which chains are made.
/// </summary>
/// <remarks>
/// Strong link: if one candidate is false, the other is true. Weak link: they can't both be true.
/// </remarks>
public static class Links
{
	public static bool AreStronglyLinked(SudokuGrid grid, Candidate first, Candidate second) =>
		FindStrongLinks(grid, first).Contains(second);

	public static bool AreWeaklyLinked(Candidate first, Candidate second) =>
		first.Position == second.Position
			? first.Digit != second.Digit
			: first.Digit == second.Digit && first.Position.SharesUnitWith(second.Position);

	/// <summary>
	/// Returns the candidates that become true if the given one is false.
	/// </summary>
	public static Candidate[] FindStrongLinks(SudokuGrid grid, Candidate candidate)
	{
		var (cell, digit) = candidate;
		var links = Unit.All
			.Where(unit => unit.Cells.Contains(cell))
			.Select(unit => unit.CellsWith(grid, digit))
			.Where(cells => cells.Length == 2)
			.Select(cells => new Candidate(cells[0] == cell ? cells[1] : cells[0], digit));

		if (grid[cell].Candidates.Count == 2)
			links = links.Append(new Candidate(cell, grid[cell].Candidates.First(other => other != digit)));
		return links.Distinct().ToArray();
	}
}
