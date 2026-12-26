using Art.Solving;

namespace Art.Generation;

/// <summary>
/// The criteria used to generate a puzzle.
/// </summary>
/// <param name="Name">The name shown to the player.</param>
/// <param name="GivenDigits">The number of given digits to aim for. There may be more if removing one would allow several solutions.</param>
/// <param name="Techniques">The techniques that are enough to solve the puzzle, from the easiest to the hardest.</param>
/// <param name="Requirements">The techniques that the puzzle must require.</param>
public record Difficulty(string Name, int GivenDigits, ITechnique[] Techniques, params Requirement[] Requirements)
{
	/// <summary>
	/// Whether the given digits are symmetrical. It looks better, but there are seldom fewer than 26 of them.
	/// </summary>
	public bool IsSymmetrical { get; init; } = true;

	/// <summary>
	/// The levels, from the easiest to the hardest. The number of advanced steps is limited to keep the puzzles pleasant.
	/// </summary>
	public static Difficulty[] All { get; } =
	[
		new("Facile", 38, UpTo(TechniqueLevel.Singles)),
		new("Moyen", 32, UpTo(TechniqueLevel.LockedCandidates), new Requirement(Only(TechniqueLevel.LockedCandidates), 2)),
		new("Difficile", 28, UpTo(TechniqueLevel.Subsets), new Requirement(Only(TechniqueLevel.Subsets), 2)),
		new("Expert", 26, UpTo(TechniqueLevel.Patterns), new Requirement(Only(TechniqueLevel.Patterns), 1, 3)),
		new("Extrême", 24, UpTo(TechniqueLevel.Chains),
			new Requirement(Only(TechniqueLevel.Chains), 1),
			new Requirement(Only(TechniqueLevel.Patterns, TechniqueLevel.Chains), 1, 3)),
		new("Diabolique", 22, UpTo(TechniqueLevel.Chains),
			new Requirement(Only(TechniqueLevel.Chains), 1),
			new Requirement(Only(TechniqueLevel.Patterns, TechniqueLevel.Chains), 4, 6))
		{
			IsSymmetrical = false
		}
	];

	static ITechnique[] UpTo(TechniqueLevel level) =>
		Solver.Techniques.Where(technique => technique.Level <= level).ToArray();

	static ITechnique[] Only(params TechniqueLevel[] levels) =>
		Solver.Techniques.Where(technique => levels.Contains(technique.Level)).ToArray();
}
