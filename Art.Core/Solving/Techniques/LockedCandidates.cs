using Art.Models;

namespace Art.Solving.Techniques;

/// <summary>
/// A digit restricted to the intersection of a box with a row or a column.
/// </summary>
public class LockedCandidates : ITechnique
{
	public string Name => "Candidats verrouillés";

	public TechniqueLevel Level => TechniqueLevel.LockedCandidates;

	public IEnumerable<Step> FindSteps(SudokuGrid grid)
	{
		foreach (var unit in Unit.All)
		{
			for (var digit = 1; digit <= SudokuGrid.Size; digit++)
			{
				var cells = unit.CellsWith(grid, digit);
				if (cells.Length is not (2 or 3))
					continue;

				foreach (var other in Unit.All.Where(other => other != unit && cells.All(other.Cells.Contains)))
				{
					var eliminations = other.CellsWith(grid, digit).Except(cells).ToArray();
					if (eliminations.Length == 0)
						continue;

					yield return new Step(Name,
						$"Dans {unit.Name}, le {digit} se trouve forcément dans {other.Name}. On peut le retirer ailleurs dans {other.Name}.")
					{
						Cells = [.. unit.Cells.Union(other.Cells)],
						Pattern = [.. cells.Select(cell => new Candidate(cell, digit))],
						Eliminations = [.. eliminations.Select(cell => new Candidate(cell, digit))]
					};
				}
			}
		}
	}
}
