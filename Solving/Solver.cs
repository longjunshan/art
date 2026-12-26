using Art.Models;

namespace Art.Solving;

/// <summary>
/// Finds the steps that move a grid forward, by applying the techniques a player would use.
/// </summary>
public static class Solver
{
	/// <summary>
	/// The techniques, from the easiest to the hardest.
	/// </summary>
	static readonly Func<SudokuGrid, IEnumerable<Step>>[] Techniques =
	[
		Singles.FindNaked,
		Singles.FindHidden,
		Intersections.Find,
		grid => Subsets.FindNaked(grid, 2),
		grid => Subsets.FindHidden(grid, 2),
		grid => Subsets.FindNaked(grid, 3),
		grid => Subsets.FindHidden(grid, 3),
		grid => Fish.Find(grid, 2),
		grid => Chains.Find(grid, 4, 4),
		grid => Chains.Find(grid, 5, 6),
		grid => Fish.Find(grid, 3),
		grid => Subsets.FindNaked(grid, 4),
		grid => Subsets.FindHidden(grid, 4),
		grid => Fish.Find(grid, 4)
	];

	/// <summary>
	/// Returns the possible steps, easiest first. Steps that bring nothing more than easier ones are left out,
	/// and long chains are only there when nothing else is possible.
	/// </summary>
	public static Step[] FindSteps(SudokuGrid grid)
	{
		if (FindCorrection(grid) is Step correction)
			return [correction];

		var steps = WithoutRepeats(Techniques.SelectMany(find => find(grid)));
		return steps.Length > 0 ? steps : WithoutRepeats(Chains.Find(grid, 7, 10));
	}

	static Step[] WithoutRepeats(IEnumerable<Step> steps)
	{
		var knownEffects = new HashSet<(Candidate, bool)>();
		return steps.Where(step => EffectsOf(step).Count(knownEffects.Add) > 0).ToArray();
	}

	static IEnumerable<(Candidate, bool)> EffectsOf(Step step)
	{
		if (step.Placement is Candidate placement)
			yield return (placement, true);
		foreach (var elimination in step.Eliminations)
			yield return (elimination, false);
	}

	/// <summary>
	/// The techniques rely on the candidates of the player, so these must be complete and right.
	/// </summary>
	static Step? FindCorrection(SudokuGrid grid)
	{
		var cells = Unit.Rows.SelectMany(row => row.Cells).ToArray();

		var wrongCells = cells.Where(cell => grid[cell].Value is int value && value != grid.SolutionAt(cell)).ToArray();
		if (wrongCells.Length > 0)
			return Correction("Erreur de saisie", "Un ou plusieurs chiffres saisis ne mènent pas à la solution. On peut vider ces cases.", wrongCells);

		var emptyCells = cells.Where(cell => grid[cell].Value is null).ToArray();
		var cellsWithoutCandidates = emptyCells.Where(cell => grid[cell].Candidates.Count == 0).ToArray();
		if (cellsWithoutCandidates.Length > 0)
			return Correction("Candidats à compléter", "Les astuces s'appuient sur les candidats. On peut remplir ceux des cases qui n'en ont pas.", cellsWithoutCandidates);

		var incompleteCells = emptyCells.Where(cell => !grid[cell].Candidates.Contains(grid.SolutionAt(cell))).ToArray();
		if (incompleteCells.Length > 0)
			return Correction("Candidat manquant", "Un candidat nécessaire a été retiré de ces cases. On peut remettre tous leurs candidats possibles.", incompleteCells);

		var impossibleCandidates = emptyCells
			.SelectMany(cell => grid[cell].Candidates.Where(digit => grid.IsUsedByPeer(cell.Row, cell.Column, digit)).Select(digit => new Candidate(cell, digit)))
			.ToArray();
		if (impossibleCandidates.Length == 0)
			return null;

		return new Step("Candidats impossibles", "Ces candidats sont déjà placés sur la même ligne, la même colonne ou dans le même bloc. On peut les retirer.")
		{
			Eliminations = impossibleCandidates
		};
	}

	static Step Correction(string technique, string explanation, Position[] cells) =>
		new(technique, explanation) { CellsToRefill = cells, Cells = cells };
}
