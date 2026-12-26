using Art.Models;
using Art.Solving.Techniques;

namespace Art.Solving;

/// <summary>
/// Finds the steps that move a grid forward, by applying the techniques a player would use.
/// </summary>
public static class Solver
{
	/// <summary>
	/// The techniques, from the easiest to the hardest.
	/// </summary>
	public static ITechnique[] Techniques { get; } =
	[
		new NakedSingle(),
		new HiddenSingle(),
		new LockedCandidates(),
		new NakedSubset("Paire nue", TechniqueLevel.Subsets, 2),
		new HiddenSubset("Paire cachée", TechniqueLevel.Subsets, 2),
		new NakedSubset("Triplet nu", TechniqueLevel.Subsets, 3),
		new HiddenSubset("Triplet caché", TechniqueLevel.Subsets, 3),
		new Fish("X-Wing", TechniqueLevel.Patterns, 2),
		new Skyscraper(),
		new TwoStringKite(),
		new TurbotFish(),
		new XYWing(),
		new WWing(),
		new XChain(),
		new Fish("Swordfish", TechniqueLevel.Chains, 3),
		new NakedSubset("Quadruplet nu", TechniqueLevel.HintsOnly, 4),
		new HiddenSubset("Quadruplet caché", TechniqueLevel.HintsOnly, 4),
		new Fish("Jellyfish", TechniqueLevel.Chains, 4),
		new UnnamedChain(4, 6)
	];

	/// <summary>
	/// The techniques to try when the others find nothing.
	/// </summary>
	public static ITechnique[] LastResortTechniques { get; } = [new XYChain(), new UnnamedChain(7, 10)];

	public static ITechnique[] AllTechniques { get; } = [.. Techniques, .. LastResortTechniques];

	/// <summary>
	/// Returns the possible steps, easiest first. Steps that bring nothing more than easier ones are left out.
	/// </summary>
	public static Step[] FindSteps(SudokuGrid grid)
	{
		if (FindCorrection(grid) is Step correction)
			return [correction];

		var steps = FindSteps(grid, Techniques);
		return steps.Length > 0 ? steps : FindSteps(grid, LastResortTechniques);
	}

	/// <summary>
	/// Returns the first step found with the given techniques, or null if there is none.
	/// </summary>
	public static (ITechnique Technique, Step Step)? FindFirstStep(SudokuGrid grid, IEnumerable<ITechnique> techniques)
	{
		foreach (var technique in techniques)
		{
			if (technique.FindSteps(grid).FirstOrDefault() is Step step)
				return (technique, step);
		}
		return null;
	}

	static Step[] FindSteps(SudokuGrid grid, ITechnique[] techniques)
	{
		var knownEffects = new HashSet<(Candidate, bool)>();
		return techniques
			.SelectMany(technique => technique.FindSteps(grid).Select(step => step with { Cost = technique.Level.Points() }))
			.Where(step => EffectsOf(step).Count(knownEffects.Add) > 0)
			.ToArray();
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
