using Art.Solving;

namespace Art.Generation;

/// <summary>
/// The settings used to generate the puzzles of a level.
/// </summary>
/// <param name="Name">The name shown to the player.</param>
/// <param name="HardestTechnique">The hardest techniques that a puzzle must require.</param>
/// <param name="GivenDigits">The number of given digits to aim for. There may be more if removing one would allow several solutions.</param>
/// <param name="MinSteps">The minimum number of steps that use the hardest techniques.</param>
/// <param name="MinAdvancedSteps">The minimum number of steps that use at least <see cref="TechniqueLevel.Patterns"/>.</param>
/// <param name="MaxAdvancedSteps">The maximum number of these steps, to keep the puzzle pleasant.</param>
public record Difficulty(
	string Name, TechniqueLevel HardestTechnique, int GivenDigits, int MinSteps, int MinAdvancedSteps = 0, int MaxAdvancedSteps = 0)
{
	/// <summary>
	/// The levels, from the easiest to the hardest.
	/// </summary>
	public static Difficulty[] All { get; } =
	[
		new("Facile", TechniqueLevel.Singles, 38, 1),
		new("Moyen", TechniqueLevel.LockedCandidates, 32, 2),
		new("Difficile", TechniqueLevel.Subsets, 28, 2),
		new("Expert", TechniqueLevel.Patterns, 26, 1, 1, 3),
		new("Extrême", TechniqueLevel.Chains, 24, 1, 1, 3),
		new("Diabolique", TechniqueLevel.Chains, 24, 1, 4, 6)
	];
}
