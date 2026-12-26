using Art.Models;

namespace Art.Solving;

/// <summary>
/// Pairs, triples and quads: as many digits as cells inside a row, column or box.
/// </summary>
public static class Subsets
{
	static readonly string[] Names = ["", "", "Paire", "Triplet", "Quadruplet"];

	public static IEnumerable<Step> FindNaked(SudokuGrid grid, int size)
	{
		foreach (var unit in Unit.All)
		{
			var emptyCells = unit.Cells.Where(cell => grid[cell].Candidates.Count > 0).ToArray();
			foreach (var cells in emptyCells.Where(cell => grid[cell].Candidates.Count <= size).ToArray().Combinations(size))
			{
				var digits = cells.SelectMany(cell => grid[cell].Candidates).Distinct().Order().ToArray();
				if (digits.Length != size)
					continue;

				var eliminations = CandidatesOf(grid, emptyCells.Except(cells)).Where(candidate => digits.Contains(candidate.Digit)).ToArray();
				if (eliminations.Length == 0)
					continue;

				yield return new Step($"{Names[size]} {(size == 2 ? "nue" : "nu")}",
					$"Dans {unit.Name}, les cases {cells.ToText()} se partagent les chiffres {digits.ToText()}. On peut retirer ces chiffres ailleurs dans {unit.Name}.")
				{
					Cells = unit.Cells,
					Pattern = CandidatesOf(grid, cells).ToArray(),
					Eliminations = eliminations
				};
			}
		}
	}

	public static IEnumerable<Step> FindHidden(SudokuGrid grid, int size)
	{
		foreach (var unit in Unit.All)
		{
			var cellsByDigit = Enumerable.Range(1, SudokuGrid.Size).ToDictionary(digit => digit, digit => unit.CellsWith(grid, digit));
			var possibleDigits = cellsByDigit.Keys.Where(digit => cellsByDigit[digit].Length > 0 && cellsByDigit[digit].Length <= size).ToArray();
			foreach (var digits in possibleDigits.Combinations(size))
			{
				var cells = digits.SelectMany(digit => cellsByDigit[digit]).Distinct().OrderBy(cell => (cell.Row, cell.Column)).ToArray();
				if (cells.Length != size)
					continue;

				var candidates = CandidatesOf(grid, cells).ToLookup(candidate => digits.Contains(candidate.Digit));
				if (!candidates[false].Any())
					continue;

				yield return new Step($"{Names[size]} {(size == 2 ? "cachée" : "caché")}",
					$"Dans {unit.Name}, les chiffres {digits.ToText()} n'ont de place que dans les cases {cells.ToText()}. On peut retirer les autres candidats de ces cases.")
				{
					Cells = unit.Cells,
					Pattern = candidates[true].ToArray(),
					Eliminations = candidates[false].ToArray()
				};
			}
		}
	}

	static IEnumerable<Candidate> CandidatesOf(SudokuGrid grid, IEnumerable<Position> cells) =>
		cells.SelectMany(cell => grid[cell].Candidates.Select(digit => new Candidate(cell, digit)));
}
