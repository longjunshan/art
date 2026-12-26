using Art.Models;
using Art.Solving;

namespace Art.History;

/// <summary>
/// The points earned by completing a puzzle.
/// </summary>
/// <param name="PuzzleValue">The points of all the steps needed to solve the puzzle.</param>
/// <param name="HintCost">The points of the steps revealed by hints.</param>
/// <param name="SpeedBonus">The points added for a quick resolution.</param>
public record Score(int PuzzleValue, int HintCost, int SpeedBonus)
{
	/// <summary>
	/// The seconds allowed for each point of the puzzle, to get half of the maximum bonus.
	/// </summary>
	const double SecondsPerPoint = 1;

	public int Total => PuzzleValue - HintCost + SpeedBonus;

	/// <summary>
	/// Calculates the score of a completed puzzle. The bonus doubles the points of an instant resolution,
	/// then decreases with time without ever becoming a penalty.
	/// </summary>
	public static Score Create(int puzzleValue, int hintCost, TimeSpan playTime)
	{
		hintCost = Math.Min(hintCost, puzzleValue);
		var expectedSeconds = puzzleValue * SecondsPerPoint;
		var bonus = (puzzleValue - hintCost) * expectedSeconds / (expectedSeconds + playTime.TotalSeconds);
		return new Score(puzzleValue, hintCost, (int)Math.Round(bonus));
	}

	/// <summary>
	/// Adds up the points of a puzzle, solved like a player who always uses the easiest technique.
	/// </summary>
	public static int ValueOf(string values)
	{
		var grid = new SudokuGrid();
		grid.Load(values);
		grid.FillCandidates();

		var points = 0;
		while (Solver.FindFirstStep(grid, Solver.AllTechniques) is var (technique, step))
		{
			points += technique.Level.Points();
			grid.Apply(step);
		}
		return points;
	}
}
