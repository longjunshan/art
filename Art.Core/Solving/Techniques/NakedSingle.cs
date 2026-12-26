using Art.Models;

namespace Art.Solving.Techniques;

/// <summary>
/// A cell with a single candidate left.
/// </summary>
public class NakedSingle : ITechnique
{
	public string Name => "Singleton nu";

	public TechniqueLevel Level => TechniqueLevel.Singles;

	public IEnumerable<Step> FindSteps(SudokuGrid grid)
	{
		foreach (var cell in Unit.Rows.SelectMany(row => row.Cells))
		{
			if (grid[cell].Candidates.Count != 1)
				continue;

			var candidate = new Candidate(cell, grid[cell].Candidates.First());
			yield return new Step(Name, $"Le {candidate.Digit} est le seul candidat restant en {cell}.")
			{
				Placement = candidate,
				Cells = [cell],
				Pattern = [candidate]
			};
		}
	}
}
