namespace Art.Models;

/// <summary>
/// A puzzle being solved. As text, a grid is a string of 81 digits, row by row, with 0 for the empty cells.
/// </summary>
public class SudokuGrid
{
	public const int Size = 9;
	public const int CellCount = Size * Size;

	public static int[] AllDigits { get; } = [.. Enumerable.Range(1, Size)];

	readonly SudokuCell[] cells = [.. Position.All.Select(_ => new SudokuCell())];
	readonly Stack<CellState[]> undoStack = new();
	readonly string solution = "";

	/// <summary>
	/// Raised after every change, including those that are undone.
	/// </summary>
	public event Action? Changed;

	/// <summary>
	/// Raised after <see cref="Changed"/>, when a digit has been placed.
	/// </summary>
	public event Action<Position>? DigitPlaced;

	/// <summary>
	/// Creates an empty grid.
	/// </summary>
	public SudokuGrid()
	{
	}

	/// <summary>
	/// Creates a grid that holds the given digits of a puzzle.
	/// </summary>
	public SudokuGrid(string puzzle)
	{
		solution = BruteForce.Solve(puzzle);
		SetValues(puzzle);
		foreach (var cell in cells)
			cell.IsGiven = !cell.IsEmpty;
	}

	public SudokuCell this[Position position] => cells[position.Index];

	public string Digits => string.Concat(cells.Select(cell => cell.Value ?? 0));

	/// <summary>
	/// The candidates of the 81 cells, separated by commas, or an empty string if there are none.
	/// </summary>
	public string Candidates =>
		cells.All(cell => cell.Candidates.Count == 0)
			? ""
			: string.Join(',', cells.Select(cell => string.Concat(cell.Candidates.Order())));

	public bool IsSolved => Digits == solution;

	/// <summary>
	/// Whether the grid only holds the given digits.
	/// </summary>
	public bool IsUntouched => cells.All(cell => (cell.IsGiven || cell.IsEmpty) && cell.Candidates.Count == 0);

	public int SolutionAt(Position position) => solution[position.Index] - '0';

	/// <summary>
	/// Whether a cell holds a digit that doesn't lead to the solution.
	/// </summary>
	public bool IsWrong(Position position) => this[position].Value is int value && value != SolutionAt(position);

	public IEnumerable<Candidate> CandidatesIn(IEnumerable<Position> positions) =>
		positions.SelectMany(position => this[position].Candidates.Select(digit => new Candidate(position, digit)));

	/// <summary>
	/// The number of times that a digit still has to be placed.
	/// </summary>
	public int RemainingCount(int digit) => Math.Max(0, Size - cells.Count(cell => cell.Value == digit));

	/// <summary>
	/// Whether a digit is in every row, column and box, without duplicates.
	/// </summary>
	public bool IsComplete(int digit) => Unit.All.All(unit => unit.Cells.Count(cell => this[cell].Value == digit) == 1);

	/// <summary>
	/// Whether a row, column or box is full, without duplicates.
	/// </summary>
	public bool IsComplete(Unit unit) => unit.Cells.Select(cell => this[cell].Value).OfType<int>().Distinct().Count() == Size;

	public bool HasConflict(Position position) => this[position].Value is int value && IsUsedByPeer(position, value);

	public bool IsUsedByPeer(Position position, int digit) => position.Peers.Any(peer => this[peer].Value == digit);

	/// <summary>
	/// Restores the progress saved from <see cref="Digits"/> and <see cref="Candidates"/>.
	/// </summary>
	public void Restore(string digits, string candidates)
	{
		SetValues(digits);
		if (candidates == "")
			return;

		foreach (var (cell, cellCandidates) in cells.Zip(candidates.Split(',')))
			cell.Candidates.UnionWith(cellCandidates.Select(digit => digit - '0'));
	}

	/// <summary>
	/// Adds a candidate to a cell, or removes it if it is already there.
	/// </summary>
	public void ToggleCandidate(Position position, int digit) => Change(() =>
	{
		var candidates = this[position].Candidates;
		if (!candidates.Remove(digit))
			candidates.Add(digit);
	});

	/// <summary>
	/// Places a digit in a cell, or erases it if the cell already holds it.
	/// </summary>
	public void ToggleValue(Position position, int digit)
	{
		if (this[position].Value == digit)
			Change(() => this[position].Value = null);
		else
			Place(new Candidate(position, digit));
	}

	/// <summary>
	/// Places a digit and removes it from the candidates of the same row, column and box.
	/// </summary>
	public void Place(Candidate candidate)
	{
		var (position, digit) = candidate;
		Change(() =>
		{
			this[position].Value = digit;
			this[position].Candidates.Clear();
			foreach (var peer in position.Peers)
				this[peer].Candidates.Remove(digit);
		});
		DigitPlaced?.Invoke(position);
	}

	public void RemoveCandidates(IEnumerable<Candidate> candidates) => Change(() =>
	{
		foreach (var (position, digit) in candidates)
			this[position].Candidates.Remove(digit);
	});

	/// <summary>
	/// Fills every empty cell with the digits missing from its row, column and box.
	/// </summary>
	public void FillCandidates() => Change(() => FillCandidates(Position.All));

	/// <summary>
	/// Empties some cells, then fills them with all their possible candidates.
	/// </summary>
	public void Refill(Position[] positions) => Change(() =>
	{
		foreach (var position in positions)
			this[position].Value = null;
		FillCandidates(positions);
	});

	/// <summary>
	/// Places all the digits of the solution.
	/// </summary>
	public void FillSolution() => Change(() =>
	{
		SetValues(solution);
		foreach (var cell in cells)
			cell.Candidates.Clear();
	});

	/// <summary>
	/// Erases everything except the given digits.
	/// </summary>
	public void Restart() => Change(() =>
	{
		foreach (var cell in cells)
		{
			if (!cell.IsGiven)
				cell.Value = null;
			cell.Candidates.Clear();
		}
	});

	/// <summary>
	/// Reverts the last change, if any.
	/// </summary>
	public void Undo()
	{
		if (!undoStack.TryPop(out var states))
			return;

		foreach (var (cell, state) in cells.Zip(states))
		{
			cell.Value = state.Value;
			cell.Candidates.Clear();
			cell.Candidates.UnionWith(state.Candidates);
		}
		Changed?.Invoke();
	}

	void Change(Action change)
	{
		undoStack.Push([.. cells.Select(cell => new CellState(cell.Value, [.. cell.Candidates]))]);
		change();
		Changed?.Invoke();
	}

	void SetValues(string digits)
	{
		foreach (var (cell, digit) in cells.Zip(digits))
			cell.Value = digit == '0' ? null : digit - '0';
	}

	void FillCandidates(IEnumerable<Position> positions)
	{
		foreach (var position in positions)
		{
			var cell = this[position];
			cell.Candidates.Clear();
			if (cell.IsEmpty)
				cell.Candidates.UnionWith(AllDigits.Where(digit => !IsUsedByPeer(position, digit)));
		}
	}

	record struct CellState(int? Value, int[] Candidates);
}
