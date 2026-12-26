using Art.Models;

namespace Art.Solving.Techniques;

/// <summary>
/// As many cells as digits that share the same candidates, in a row, column or box: pair, triple or quad.
/// </summary>
public class NakedSubset(string name, TechniqueLevel level, int size) : ITechnique
{
	public string Name => name;

	public TechniqueLevel Level => level;

	public IEnumerable<Step> FindSteps(SudokuGrid grid)
	{
		foreach (var unit in Unit.All)
		{
			var emptyCells = unit.Cells.Where(cell => grid[cell].Candidates.Count > 0).ToArray();
			var possibleCells = emptyCells.Where(cell => grid[cell].Candidates.Count <= size).ToArray();
			foreach (var cells in possibleCells.Combinations(size))
			{
				var digits = cells.SelectMany(cell => grid[cell].Candidates).Distinct().Order().ToArray();
				if (digits.Length != size)
					continue;

				var eliminations = grid.CandidatesIn(emptyCells.Except(cells)).Where(candidate => digits.Contains(candidate.Digit)).ToArray();
				if (eliminations.Length == 0)
					continue;

				yield return new Step(Name,
					$"Dans {unit.Name}, les cases {cells.ToText()} se partagent les chiffres {digits.ToText()}. On peut retirer ces chiffres ailleurs dans {unit.Name}.")
				{
					Cells = unit.Cells,
					Pattern = [.. grid.CandidatesIn(cells)],
					Eliminations = eliminations
				};
			}
		}
	}
}
