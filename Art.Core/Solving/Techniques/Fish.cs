using Art.Models;

namespace Art.Solving.Techniques;

/// <summary>
/// A digit that occupies the same columns in as many rows, or the reverse: X-Wing, Swordfish or Jellyfish.
/// </summary>
public class Fish(string name, TechniqueLevel level, int size) : ITechnique
{
	public string Name => name;

	public TechniqueLevel Level => level;

	public IEnumerable<Step> FindSteps(SudokuGrid grid) =>
		FindSteps(grid, Unit.Rows, Unit.Columns, "lignes", "colonnes")
			.Concat(FindSteps(grid, Unit.Columns, Unit.Rows, "colonnes", "lignes"));

	IEnumerable<Step> FindSteps(SudokuGrid grid, Unit[] units, Unit[] crossingUnits, string unitName, string crossingName)
	{
		foreach (var digit in SudokuGrid.AllDigits)
		{
			var possibleUnits = units.Where(unit => unit.CellsWith(grid, digit).Length is var count && count >= 2 && count <= size).ToArray();
			foreach (var baseUnits in possibleUnits.Combinations(size))
			{
				var cells = baseUnits.SelectMany(unit => unit.CellsWith(grid, digit)).ToArray();
				var coverUnits = crossingUnits.Where(unit => unit.Cells.Intersect(cells).Any()).ToArray();
				if (coverUnits.Length != size)
					continue;

				var otherCells = coverUnits.SelectMany(unit => unit.CellsWith(grid, digit)).Except(cells).ToArray();
				if (otherCells.Length == 0)
					continue;

				yield return new Step(Name,
					$"Dans les {unitName} {baseUnits.Select(unit => unit.Number).ToText()}, le {digit} n'est possible que dans les {crossingName} {coverUnits.Select(unit => unit.Number).ToText()}. On peut le retirer ailleurs dans ces {crossingName}.")
				{
					Cells = [.. baseUnits.Concat(coverUnits).SelectMany(unit => unit.Cells).Distinct()],
					Pattern = cells.WithDigit(digit),
					Eliminations = otherCells.WithDigit(digit)
				};
			}
		}
	}
}
