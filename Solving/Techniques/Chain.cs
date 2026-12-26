using Art.Models;

namespace Art.Solving.Techniques;

/// <summary>
/// Chains of candidates connected by alternately strong and weak links.
/// Skyscraper, 2-String Kite, XY-Wing and others are all short chains with a particular shape.
/// </summary>
/// <remarks>
/// Strong link: if one candidate is false, the other is true. Weak link: they can't both be true.
/// A chain that starts and ends with a strong link proves that at least one of its ends is true.
/// </remarks>
public abstract class Chain(string name, TechniqueLevel level, int minLength, int maxLength) : ITechnique
{
	public string Name => name;

	public TechniqueLevel Level => level;

	/// <summary>
	/// Finds the chains that have the shape of the technique, shortest first.
	/// </summary>
	public IEnumerable<Step> FindSteps(SudokuGrid grid)
	{
		var candidates = grid.CandidatesOf(Unit.Rows.SelectMany(row => row.Cells)).ToArray();
		var strongLinks = candidates.ToDictionary(candidate => candidate, candidate => StrongLinks(grid, candidate));
		var weakLinks = candidates.ToDictionary(candidate => candidate, candidate => candidates.Where(other => AreWeaklyLinked(candidate, other)).ToArray());

		return candidates
			.SelectMany(start => FindFrom(start, strongLinks, weakLinks))
			.Where(chain => chain.Length >= minLength && HasShape(grid, chain))
			.OrderBy(chain => chain.Length)
			.Select(chain => ToStep(chain, weakLinks))
			.Where(step => step.Placement is not null || step.Eliminations.Length > 0);
	}

	protected abstract bool HasShape(SudokuGrid grid, Candidate[] chain);

	/// <summary>
	/// Whether both ends are the same digit in different cells.
	/// </summary>
	protected static bool HasSameDigitAtBothEnds(Candidate[] chain) =>
		chain[0].Digit == chain[^1].Digit && chain[0] != chain[^1];

	protected static bool HasSingleDigit(Candidate[] chain) =>
		HasSameDigitAtBothEnds(chain) && chain.All(candidate => candidate.Digit == chain[0].Digit);

	/// <summary>
	/// Tells, for each strong link, whether it is inside a cell. Such a cell has only two candidates.
	/// </summary>
	protected static bool[] StrongLinksInsideCells(Candidate[] chain) =>
		chain.Chunk(2).Select(link => link[0].Position == link[1].Position).ToArray();

	/// <summary>
	/// Whether the two candidates are the only ones for their digit in one of the units.
	/// </summary>
	protected static bool AreStronglyLinkedIn(Unit[] units, SudokuGrid grid, Candidate first, Candidate second) =>
		units.Any(unit => unit.CellsWith(grid, first.Digit) is { Length: 2 } cells
			&& cells.Contains(first.Position) && cells.Contains(second.Position));

	/// <summary>
	/// Supposes that the start is false and follows the consequences, to find every candidate that becomes true.
	/// </summary>
	IEnumerable<Candidate[]> FindFrom(
		Candidate start, Dictionary<Candidate, Candidate[]> strongLinks, Dictionary<Candidate, Candidate[]> weakLinks)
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

	Step ToStep(Candidate[] chain, Dictionary<Candidate, Candidate[]> weakLinks)
	{
		var (start, end) = (chain[0], chain[^1]);
		if (start == end)
		{
			return new Step(Name,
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
		return new Step(Name, explanation)
		{
			Eliminations = weakLinks[start].Intersect(weakLinks[end]).ToArray(),
			Pattern = [start, end],
			Chain = chain
		};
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
