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
			foreach (var digit in SudokuGrid.AllDigits)
			{
				var cells = unit.CellsWith(grid, digit);
				if (cells.Length is not (2 or 3))
					continue;

				foreach (var other in Unit.All.Where(other => other != unit && cells.All(other.Cells.Contains)))
				{
					var otherCells = other.CellsWith(grid, digit).Except(cells).ToArray();
					if (otherCells.Length == 0)
						continue;

					yield return new Step(Name,
						$"Dans {unit.Name}, le {digit} se trouve forcément dans {other.Name}. On peut le retirer ailleurs dans {other.Name}.")
					{
						Cells = [.. unit.Cells.Union(other.Cells)],
						Pattern = cells.WithDigit(digit),
						Eliminations = otherCells.WithDigit(digit)
					};
				}
			}
		}
	}
}
