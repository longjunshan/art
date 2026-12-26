using Art.Models;

namespace Art.Solving.Techniques;

/// <summary>
/// A digit with a single possible place in a row, column or box.
/// </summary>
public class HiddenSingle : ITechnique
{
	public string Name => "Singleton caché";

	public TechniqueLevel Level => TechniqueLevel.Singles;

	public IEnumerable<Step> FindSteps(SudokuGrid grid)
	{
		foreach (var unit in Unit.All)
		{
			for (var digit = 1; digit <= SudokuGrid.Size; digit++)
			{
				var cells = unit.CellsWith(grid, digit);
				if (cells.Length != 1)
					continue;

				var candidate = new Candidate(cells[0], digit);
				yield return new Step(Name, $"Dans {unit.Name}, le {digit} n'a plus qu'une place possible : {cells[0]}.")
				{
					Placement = candidate,
					Cells = unit.Cells,
					Pattern = [candidate]
				};
			}
		}
	}
}
