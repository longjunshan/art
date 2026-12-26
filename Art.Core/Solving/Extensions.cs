using Art.Models;

namespace Art.Solving;

public static class Extensions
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
		_ => 250
	};

	/// <summary>
	/// Returns every candidate of the cells.
	/// </summary>
	public static IEnumerable<Candidate> CandidatesOf(this SudokuGrid grid, IEnumerable<Position> cells) =>
		cells.SelectMany(cell => grid[cell].Candidates.Select(digit => new Candidate(cell, digit)));

	/// <summary>
	/// Returns every way to choose the given number of items.
	/// </summary>
	public static IEnumerable<T[]> Combinations<T>(this T[] items, int size)
	{
		if (size == 0)
			return [[]];

		return Enumerable.Range(0, items.Length)
			.SelectMany(i => items[(i + 1)..].Combinations(size - 1).Select(rest => (T[])[items[i], .. rest]));
	}

	/// <summary>
	/// Lists the items in French: "1, 2 et 3".
	/// </summary>
	public static string ToText<T>(this IEnumerable<T> items)
	{
		var texts = items.Select(item => $"{item}").ToArray();
		return texts.Length < 2 ? string.Concat(texts) : $"{string.Join(", ", texts[..^1])} et {texts[^1]}";
	}
}
