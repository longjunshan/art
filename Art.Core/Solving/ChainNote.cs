using Art.Models;

namespace Art.Solving;

/// <summary>
/// A chain drawn by the player to follow a line of reasoning, from one candidate to the next.
/// </summary>
public class ChainNote(SudokuGrid grid)
{
	List<Candidate> candidates = [];

	public event Action? Changed;

	public IReadOnlyList<Candidate> Candidates => candidates;

	/// <summary>
	/// Whether all the candidates are still in the grid. Otherwise the chain no longer makes sense, unless the change is undone.
	/// </summary>
	public bool IsVisible => candidates.Count > 0 && candidates.All(IsInGrid);

	/// <summary>
	/// The chain as a string, with three digits per candidate: the zero-based row and column, then the digit.
	/// </summary>
	public string Text => string.Concat(candidates.Select(candidate => $"{candidate.Position.Row}{candidate.Position.Column}{candidate.Digit}"));

	/// <summary>
	/// Restores a chain saved from <see cref="Text"/>.
	/// </summary>
	public void Restore(string text) =>
		candidates = [.. text.Select(digit => digit - '0').Chunk(3).Select(part => new Candidate(new Position(part[0], part[1]), part[2]))];

	public void Start(Candidate candidate)
	{
		candidates = [candidate];
		Changed?.Invoke();
	}

	/// <summary>
	/// Whether the chain can go to another cell with the same digit, or change digit in its last cell.
	/// </summary>
	public bool CanContinueTo(Position cell)
	{
		if (candidates.Count == 0)
			return false;
		if (cell == candidates[^1].Position)
			return grid[cell].Candidates.Count > 1;

		var next = candidates[^1] with { Position = cell };
		var closesLoop = candidates.Count > 2 && next == candidates[0];
		return IsInGrid(next) && Links.AreWeaklyLinked(candidates[^1], next) && (closesLoop || !candidates.Contains(next));
	}

	/// <summary>
	/// Continues the chain, or returns false if it is not possible.
	/// </summary>
	public bool ContinueTo(Position cell)
	{
		if (!CanContinueTo(cell))
			return false;

		if (cell == candidates[^1].Position)
			ChangeDigit();
		else
			candidates.Add(candidates[^1] with { Position = cell });
		Changed?.Invoke();
		return true;
	}

	public void RemoveLast()
	{
		candidates.RemoveAt(candidates.Count - 1);
		Changed?.Invoke();
	}

	public void Clear()
	{
		candidates = [];
		Changed?.Invoke();
	}

	/// <summary>
	/// Links the last candidate to another digit of its cell. If it is done again, the next digit is used instead,
	/// until there are none left and the link is removed.
	/// </summary>
	void ChangeDigit()
	{
		var last = candidates[^1];
		var isLinkedInsideCell = candidates.Count > 1 && candidates[^2].Position == last.Position;
		if (isLinkedInsideCell)
			candidates.RemoveAt(candidates.Count - 1);

		var nextDigit = grid[last.Position].Candidates
			.Order()
			.Where(digit => digit != candidates[^1].Digit && (!isLinkedInsideCell || digit > last.Digit))
			.FirstOrDefault();
		if (nextDigit > 0)
			candidates.Add(last with { Digit = nextDigit });
	}

	bool IsInGrid(Candidate candidate) => grid[candidate.Position].Candidates.Contains(candidate.Digit);
}
