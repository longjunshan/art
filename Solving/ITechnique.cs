using Art.Models;

namespace Art.Solving;

/// <summary>
/// A rule that a player would use to move the puzzle forward.
/// </summary>
public interface ITechnique
{
	string Name { get; }

	TechniqueLevel Level { get; }

	/// <summary>
	/// Finds every step that the technique allows on the grid.
	/// </summary>
	IEnumerable<Step> FindSteps(SudokuGrid grid);
}
