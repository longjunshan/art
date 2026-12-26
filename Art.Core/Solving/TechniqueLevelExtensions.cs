namespace Art.Solving;

public static class TechniqueLevelExtensions
{
	/// <summary>
	/// The points earned by a step that uses a technique of this level.
	/// </summary>
	public static int Points(this TechniqueLevel level) => level switch
	{
		TechniqueLevel.Singles => 10,
		TechniqueLevel.LockedCandidates => 30,
		TechniqueLevel.Subsets => 50,
		TechniqueLevel.Patterns => 150,
		TechniqueLevel.Chains => 200,
		TechniqueLevel.HintsOnly => 250,
		_ => throw new ArgumentOutOfRangeException(nameof(level))
	};
}
