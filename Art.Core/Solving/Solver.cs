using Art.Models;
using Art.Solving.Techniques;

namespace Art.Solving;

/// <summary>
/// Finds the steps that move a grid forward, by applying the techniques a player would use.
/// </summary>
public static class Solver
{
	/// <summary>
	/// The largest number of cells that the app may fill for the player at the end of a puzzle.
	/// </summary>
	const int MaxEndingLength = 9;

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
	static readonly ITechnique[] LastResortTechniques = [new XYChain(), new UnnamedChain(7, 10)];

	public static ITechnique[] AllTechniques { get; } = [.. Techniques, .. LastResortTechniques];

	/// <summary>
	/// Returns the possible steps, easiest first. Steps that bring nothing more than easier ones are left out.
	/// </summary>
	public static Step[] FindSteps(SudokuGrid grid)
	{
		if (MistakeFinder.FindCorrection(grid) is Step correction)
			return [correction];

		var steps = FindSteps(grid, Techniques);
		return steps.Length > 0 ? steps : FindSteps(grid, LastResortTechniques);
	}

	/// <summary>
	/// Solves a puzzle like a player who always uses the first technique that works.
	/// </summary>
	public static Resolution Solve(string puzzle, ITechnique[] techniques)
	{
		var grid = new SudokuGrid(puzzle);
		grid.FillCandidates();

		var usedTechniques = new List<ITechnique>();
		while (!grid.IsSolved && FindFirstStep(grid, techniques) is (var technique, var step))
		{
			usedTechniques.Add(technique);
			step.ApplyTo(grid);
		}
		return new Resolution(usedTechniques, grid.IsSolved);
	}

	/// <summary>
	/// Returns the last cells to fill, in the order a player would find them, when there is nothing left to think about:
	/// each cell has a single candidate once the previous ones are filled. Otherwise, returns no cells.
	/// </summary>
	public static Position[] FindEnding(SudokuGrid grid)
	{
		if (Position.All.Count(cell => grid[cell].IsEmpty) > MaxEndingLength || Position.All.Any(grid.IsWrong))
			return [];

		// The candidates of the player are ignored, because they may be missing or wrong.
		var ending = new SudokuGrid(grid.Digits);
		ending.FillCandidates();

		var cells = new List<Position>();
		while (new NakedSingle().FindSteps(ending).FirstOrDefault()?.Placement is Candidate next)
		{
			ending.Place(next);
			cells.Add(next.Position);
		}
		return ending.IsSolved ? [.. cells] : [];
	}

	static (ITechnique Technique, Step Step)? FindFirstStep(SudokuGrid grid, ITechnique[] techniques)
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
		return
		[
			.. techniques
				.SelectMany(technique => technique.FindSteps(grid).Select(step => step with { Cost = technique.Level.Points() }))
				.Where(step => EffectsOf(step).Count(knownEffects.Add) > 0)
		];
	}

	static IEnumerable<(Candidate Candidate, bool IsPlaced)> EffectsOf(Step step)
	{
		if (step.Placement is Candidate placement)
			yield return (placement, true);
		foreach (var elimination in step.Eliminations)
			yield return (elimination, false);
	}
}
