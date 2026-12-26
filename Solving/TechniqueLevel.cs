namespace Art.Solving;

/// <summary>
/// The families of techniques, from the easiest to the hardest.
/// </summary>
public enum TechniqueLevel
{
	/// <summary>
	/// Singles.
	/// </summary>
	Singles,

	/// <summary>
	/// Locked candidates.
	/// </summary>
	LockedCandidates,

	/// <summary>
	/// Pairs and triples.
	/// </summary>
	Subsets,

	/// <summary>
	/// X-Wing, Skyscraper, 2-String Kite and Turbot Fish.
	/// </summary>
	Patterns,

	/// <summary>
	/// XY-Wing, W-Wing, X-Chain and other techniques with a recognizable shape.
	/// </summary>
	Chains,

	/// <summary>
	/// XY-Chain.
	/// </summary>
	LongChains,

	/// <summary>
	/// Techniques too rare or without a recognizable shape: never required by a generated puzzle.
	/// </summary>
	HintsOnly
}
