using Art.Models;

namespace Art.Solving.Techniques;

/// <summary>
/// A chain of four places for a digit that is neither a Skyscraper nor a 2-String Kite, because it uses a box.
/// </summary>
public class TurbotFish() : Chain("Turbot Fish", TechniqueLevel.Patterns, 4, 4)
{
	protected override bool HasShape(SudokuGrid grid, Candidate[] chain) =>
		HasSingleDigit(chain)
		&& !Skyscraper.IsSkyscraper(grid, chain)
		&& !TwoStringKite.IsTwoStringKite(grid, chain);
}
