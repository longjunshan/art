using Art.Models;

namespace Art.Solving;

/// <summary>
/// X-Wing, Swordfish and Jellyfish: a digit that occupies the same columns in as many rows, or the reverse.
/// </summary>
public static class Fish
{
	static readonly string[] Names = ["", "", "X-Wing", "Swordfish", "Jellyfish"];

	public static IEnumerable<Step> Find(SudokuGrid grid, int size) =>
		Find(grid, size, Unit.Rows, Unit.Columns, "lignes", "colonnes")
			.Concat(Find(grid, size, Unit.Columns, Unit.Rows, "colonnes", "lignes"));

	static IEnumerable<Step> Find(SudokuGrid grid, int size, Unit[] units, Unit[] crossUnits, string unitName, string crossName)
	{
		for (var digit = 1; digit <= SudokuGrid.Size; digit++)
		{
			var cellsByUnit = units.Select(unit => unit.CellsWith(grid, digit)).ToArray();
			var possibleUnits = Enumerable.Range(0, SudokuGrid.Size).Where(i => cellsByUnit[i].Length >= 2 && cellsByUnit[i].Length <= size).ToArray();
			foreach (var combination in possibleUnits.Combinations(size))
			{
				var cells = combination.SelectMany(i => cellsByUnit[i]).ToArray();
				var crossIndexes = Enumerable.Range(0, SudokuGrid.Size).Where(i => crossUnits[i].Cells.Intersect(cells).Any()).ToArray();
				if (crossIndexes.Length != size)
					continue;

				var eliminations = crossIndexes.SelectMany(i => crossUnits[i].CellsWith(grid, digit)).Except(cells).ToArray();
				if (eliminations.Length == 0)
					continue;

				yield return new Step(Names[size],
					$"Dans les {unitName} {combination.Select(i => i + 1).ToText()}, le {digit} n'est possible que dans les {crossName} {crossIndexes.Select(i => i + 1).ToText()}. On peut le retirer ailleurs dans ces {crossName}.")
				{
					Cells = [.. combination.SelectMany(i => units[i].Cells).Union(crossIndexes.SelectMany(i => crossUnits[i].Cells))],
					Pattern = [.. cells.Select(cell => new Candidate(cell, digit))],
					Eliminations = [.. eliminations.Select(cell => new Candidate(cell, digit))]
				};
			}
		}
	}
}
