using Art.Models;

namespace Art.Solving.Techniques;

/// <summary>
/// As many digits as cells that have no other place in a row, column or box: pair, triple or quad.
/// </summary>
public class HiddenSubset(string name, TechniqueLevel level, int size) : ITechnique
{
	public string Name => name;

	public TechniqueLevel Level => level;

	public IEnumerable<Step> FindSteps(SudokuGrid grid)
	{
		foreach (var unit in Unit.All)
		{
			var cellsByDigit = SudokuGrid.AllDigits.ToDictionary(digit => digit, digit => unit.CellsWith(grid, digit));
			var possibleDigits = SudokuGrid.AllDigits.Where(digit => cellsByDigit[digit].Length > 0 && cellsByDigit[digit].Length <= size).ToArray();
			foreach (var digits in possibleDigits.Combinations(size))
			{
				var cells = digits.SelectMany(digit => cellsByDigit[digit]).Distinct().OrderBy(cell => cell.Index).ToArray();
				if (cells.Length != size)
					continue;

				var candidates = grid.CandidatesIn(cells).ToArray();
				var eliminations = candidates.Where(candidate => !digits.Contains(candidate.Digit)).ToArray();
				if (eliminations.Length == 0)
					continue;

				yield return new Step(Name,
					$"Dans {unit.Name}, les chiffres {digits.ToText()} n'ont de place que dans les cases {cells.ToText()}. On peut retirer les autres candidats de ces cases.")
				{
					Cells = unit.Cells,
					Pattern = [.. candidates.Except(eliminations)],
					Eliminations = eliminations
				};
			}
		}
	}
}
