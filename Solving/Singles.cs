using Art.Models;

namespace Art.Solving;

/// <summary>
/// The techniques that place a digit.
/// </summary>
public static class Singles
{
	public static IEnumerable<Step> FindNaked(SudokuGrid grid)
	{
		foreach (var cell in Unit.Rows.SelectMany(row => row.Cells))
		{
			if (grid[cell].Candidates.Count != 1)
				continue;

			var candidate = new Candidate(cell, grid[cell].Candidates.First());
			yield return new Step("Singleton nu", $"Le {candidate.Digit} est le seul candidat restant en {cell}.")
			{
				Placement = candidate,
				Cells = [cell],
				Pattern = [candidate]
			};
		}
	}

	public static IEnumerable<Step> FindHidden(SudokuGrid grid)
	{
		foreach (var unit in Unit.All)
		{
			for (var digit = 1; digit <= SudokuGrid.Size; digit++)
			{
				var cells = unit.CellsWith(grid, digit);
				if (cells.Length != 1)
					continue;

				var candidate = new Candidate(cells[0], digit);
				yield return new Step("Singleton caché", $"Dans {unit.Name}, le {digit} n'a plus qu'une place possible : {cells[0]}.")
				{
					Placement = candidate,
					Cells = unit.Cells,
					Pattern = [candidate]
				};
			}
		}
	}
}
