using Art.Models;

namespace Art.Solving;

/// <summary>
/// Chains of candidates connected by alternately strong and weak links.
/// Skyscraper, 2-String Kite, XY-Wing and others are all short chains with a particular shape.
/// </summary>
/// <remarks>
/// Strong link: if one candidate is false, the other is true. Weak link: they can't both be true.
/// A chain that starts and ends with a strong link proves that at least one of its ends is true.
/// </remarks>
public static class Chains
{
	const string UnnamedChain = "Chaîne alternée";

	/// <summary>
	/// Finds the chains that have a recognizable shape.
	/// </summary>
	public static IEnumerable<Step> FindNamed(SudokuGrid grid, int minLength, int maxLength) =>
		Find(grid, minLength, maxLength).Where(step => step.Technique != UnnamedChain);

	/// <summary>
	/// Finds the chains that have between the given numbers of candidates, shortest first.
	/// </summary>
	public static IEnumerable<Step> Find(SudokuGrid grid, int minLength, int maxLength)
	{
		var candidates = Unit.Rows.SelectMany(row => row.Cells)
			.SelectMany(cell => grid[cell].Candidates.Select(digit => new Candidate(cell, digit)))
			.ToArray();
		var strongLinks = candidates.ToDictionary(candidate => candidate, candidate => StrongLinks(grid, candidate));
		var weakLinks = candidates.ToDictionary(candidate => candidate, candidate => candidates.Where(other => AreWeaklyLinked(candidate, other)).ToArray());

		return candidates
			.SelectMany(start => FindFrom(start, strongLinks, weakLinks, maxLength))
			.Where(chain => chain.Length >= minLength)
			.OrderBy(chain => chain.Length)
			.Select(chain => ToStep(grid, chain, weakLinks))
			.Where(step => step.Placement is not null || step.Eliminations.Length > 0);
	}

	/// <summary>
	/// Supposes that the start is false and follows the consequences, to find every candidate that becomes true.
	/// </summary>
	static IEnumerable<Candidate[]> FindFrom(
		Candidate start, Dictionary<Candidate, Candidate[]> strongLinks, Dictionary<Candidate, Candidate[]> weakLinks, int maxLength)
	{
		var visited = new HashSet<(Candidate, bool)> { (start, false) };
		var queue = new Queue<Candidate[]>([[start]]);
		while (queue.TryDequeue(out var chain))
		{
			var isTrue = chain.Length % 2 == 0;
			if (isTrue && chain.Length >= 4)
				yield return chain;
			if (chain.Length == maxLength)
				continue;

			foreach (var next in (isTrue ? weakLinks : strongLinks)[chain[^1]])
			{
				if (visited.Add((next, !isTrue)))
					queue.Enqueue([.. chain, next]);
			}
		}
	}

	static Step ToStep(SudokuGrid grid, Candidate[] chain, Dictionary<Candidate, Candidate[]> weakLinks)
	{
		var (start, end) = (chain[0], chain[^1]);
		if (start == end)
		{
			return new Step(UnnamedChain,
				$"Si {start.Position} ne valait pas {start.Digit}, la chaîne prouverait le contraire. Il vaut donc {start.Digit}.")
			{
				Placement = start,
				Pattern = [start],
				Chain = chain
			};
		}

		var explanation = start.Digit == end.Digit
			? $"Le {start.Digit} se trouve forcément à l'un des deux bouts de la chaîne : {start.Position} ou {end.Position}. On peut le retirer des cases qui voient les deux."
			: $"Au moins un des deux bouts de la chaîne est vrai : le {start.Digit} en {start.Position} ou le {end.Digit} en {end.Position}. On peut retirer les candidats incompatibles avec les deux.";
		return new Step(NameOf(grid, chain), explanation)
		{
			Eliminations = weakLinks[start].Intersect(weakLinks[end]).ToArray(),
			Pattern = [start, end],
			Chain = chain
		};
	}

	static string NameOf(SudokuGrid grid, Candidate[] chain)
	{
		var isSingleDigit = chain.All(candidate => candidate.Digit == chain[0].Digit);
		if (isSingleDigit)
			return chain.Length == 4 ? NameOfTurbotFish(grid, chain) : "X-Chain";

		if (chain[0].Digit != chain[^1].Digit)
			return UnnamedChain;

		// A strong link inside a cell means that the cell has only two candidates.
		var isInsideCell = chain.Chunk(2).Select(link => link[0].Position == link[1].Position).ToArray();
		return isInsideCell switch
		{
			[true, true, true] => "XY-Wing",
			[true, false, true] => "W-Wing",
			_ when isInsideCell.All(inside => inside) => "XY-Chain",
			_ => UnnamedChain
		};
	}

	static string NameOfTurbotFish(SudokuGrid grid, Candidate[] chain)
	{
		var digit = chain[0].Digit;
		bool IsStrongIn(Unit[] units, Candidate first, Candidate second) =>
			units.Any(unit => unit.CellsWith(grid, digit) is [var a, var b]
				&& (a, b) is var pair && (pair == (first.Position, second.Position) || pair == (second.Position, first.Position)));

		var firstInRow = IsStrongIn(Unit.Rows, chain[0], chain[1]);
		var firstInColumn = IsStrongIn(Unit.Columns, chain[0], chain[1]);
		var secondInRow = IsStrongIn(Unit.Rows, chain[2], chain[3]);
		var secondInColumn = IsStrongIn(Unit.Columns, chain[2], chain[3]);
		var (middle1, middle2) = (chain[1].Position, chain[2].Position);

		if ((firstInRow && secondInRow && middle1.Column == middle2.Column)
			|| (firstInColumn && secondInColumn && middle1.Row == middle2.Row))
			return "Skyscraper";

		return (firstInRow && secondInColumn) || (firstInColumn && secondInRow) ? "2-String Kite" : "Turbot Fish";
	}

	static Candidate[] StrongLinks(SudokuGrid grid, Candidate candidate)
	{
		var (cell, digit) = candidate;
		var links = Unit.All
			.Where(unit => unit.Cells.Contains(cell))
			.Select(unit => unit.CellsWith(grid, digit))
			.Where(cells => cells.Length == 2)
			.Select(cells => new Candidate(cells[0] == cell ? cells[1] : cells[0], digit));

		if (grid[cell].Candidates.Count == 2)
			links = links.Append(new Candidate(cell, grid[cell].Candidates.First(other => other != digit)));
		return links.Distinct().ToArray();
	}

	static bool AreWeaklyLinked(Candidate first, Candidate second) =>
		first.Position == second.Position
			? first.Digit != second.Digit
			: first.Digit == second.Digit
				&& SudokuGrid.ShareUnit(first.Position.Row, first.Position.Column, second.Position.Row, second.Position.Column);
}
