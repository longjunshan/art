namespace Art.Solving;

/// <summary>
/// The techniques used to solve a puzzle, one for each step.
/// </summary>
/// <param name="Techniques">The technique of each step, in order.</param>
/// <param name="IsComplete">Whether these techniques were enough to solve the whole puzzle.</param>
public record Resolution(IReadOnlyList<ITechnique> Techniques, bool IsComplete)
{
	/// <summary>
	/// The number of times that the player gets stuck, because the easy techniques are no longer enough.
	/// Several advanced steps in a row count only once.
	/// </summary>
	public int BottleneckCount => Techniques.Where((_, index) => IsAdvanced(index) && (index == 0 || !IsAdvanced(index - 1))).Count();

	bool IsAdvanced(int index) => Techniques[index].Level >= TechniqueLevel.Patterns;
}
