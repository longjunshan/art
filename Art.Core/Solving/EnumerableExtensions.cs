using Art.Models;

namespace Art.Solving;

static class EnumerableExtensions
{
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

	public static Candidate[] WithDigit(this IEnumerable<Position> cells, int digit) =>
		[.. cells.Select(cell => new Candidate(cell, digit))];

	/// <summary>
	/// Lists the items in French: "1, 2 et 3".
	/// </summary>
	public static string ToText<T>(this IEnumerable<T> items)
	{
		var texts = items.Select(item => $"{item}").ToArray();
		return texts.Length < 2 ? string.Concat(texts) : $"{string.Join(", ", texts[..^1])} et {texts[^1]}";
	}
}
