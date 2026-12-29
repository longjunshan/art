using Art.Solving;

namespace Art.Generation;

/// <summary>
/// The criteria used to generate a puzzle.
/// </summary>
/// <param name="Name">The name shown to the player.</param>
/// <param name="Description">The hardest techniques, to help the player choose.</param>
/// <param name="GivenDigits">The number of given digits.</param>
/// <param name="Techniques">The techniques that are enough to solve the puzzle, from the easiest to the hardest.</param>
/// <param name="Requirements">The techniques that the puzzle must require.</param>
public record Difficulty(string Name, string Description, int GivenDigits, ITechnique[] Techniques, params Requirement[] Requirements)
{
	/// <summary>
	/// Whether the given digits are symmetrical. It looks better, but takes too long to create with fewer than 26 digits.
	/// </summary>
	public bool IsSymmetrical { get; init; } = true;

	/// <summary>
	/// How many times, at least, the player must get stuck without an advanced technique.
	/// </summary>
	public int MinBottlenecks { get; init; }

	public static Difficulty Easy { get; } = new(
		"Facile", "Singletons, pour débuter", 38, UpTo(TechniqueLevel.Singles));

	public static Difficulty Medium { get; } = new(
		"Moyen", "Candidats verrouillés", 32, UpTo(TechniqueLevel.LockedCandidates), new Requirement(Only(TechniqueLevel.LockedCandidates), 2));

	public static Difficulty Hard { get; } = new(
		"Difficile", "Paires et triplets", 28, UpTo(TechniqueLevel.Subsets), new Requirement(Only(TechniqueLevel.Subsets), 2));

	public static Difficulty Expert { get; } = new(
		"Expert", "X-Wing, Skyscraper, Turbot Fish", 26, UpTo(TechniqueLevel.Patterns), new Requirement(Only(TechniqueLevel.Patterns), 1, 3));

	public static Difficulty Extreme { get; } = new(
		"Extrême", "XY-Wing, W-Wing, X-Chain", 24, UpTo(TechniqueLevel.Chains), new Requirement(Only(TechniqueLevel.Chains), 1))
	{
		IsSymmetrical = false,
		MinBottlenecks = 3
	};

	public static Difficulty Diabolical { get; } = new(
		"Diabolique", "Chaînes alternées", 22, UpTo(TechniqueLevel.Hardest), new Requirement(Only(TechniqueLevel.Hardest), 1))
	{
		IsSymmetrical = false,
		MinBottlenecks = 4
	};

	/// <summary>
	/// The levels, from the easiest to the hardest.
	/// </summary>
	public static Difficulty[] All { get; } = [Easy, Medium, Hard, Expert, Extreme, Diabolical];

	/// <summary>
	/// Returns the level with a name, or null if there is none.
	/// </summary>
	public static Difficulty? Find(string name) => All.FirstOrDefault(difficulty => difficulty.Name == name);

	static ITechnique[] UpTo(TechniqueLevel level) =>
		[.. Solver.Techniques.Where(technique => technique.Level <= level)];

	static ITechnique[] Only(TechniqueLevel level) =>
		[.. Solver.Techniques.Where(technique => technique.Level == level)];
}
