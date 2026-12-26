using Art.Solving;

namespace Art.Models;

public class SudokuGrid
{
	public const int Size = 9;

	int[] solution = [];
	readonly Stack<(int? Value, int[] Candidates)[]> history = new();

	/// <summary>
	/// The cells, indexed by zero-based row and column.
	/// </summary>
	public SudokuCell[,] Cells { get; } = new SudokuCell[Size, Size];

	public SudokuCell this[Position position] => Cells[position.Row, position.Column];

	/// <summary>
	/// Raised when the player or a hint has placed a digit.
	/// </summary>
	public event Action<Position>? DigitPlaced;

	public SudokuGrid()
	{
		for (var row = 0; row < Size; row++)
			for (var column = 0; column < Size; column++)
				Cells[row, column] = new SudokuCell();
	}

	/// <summary>
	/// Fills the grid from the 81 digits of a puzzle, with 0 for the empty cells.
	/// </summary>
	public void Load(string values)
	{
		for (var i = 0; i < Cells.Length; i++)
		{
			var digit = values[i] - '0';
			var cell = Cells[i / Size, i % Size];
			cell.Value = digit == 0 ? null : digit;
			cell.IsGiven = digit != 0;
			cell.Candidates.Clear();
		}
		solution = BruteForce.Solve(values);
	}

	/// <summary>
	/// The 81 digits of the grid, with 0 for the empty cells.
	/// </summary>
	public string Digits => string.Concat(Cells.Cast<SudokuCell>().Select(cell => cell.Value ?? 0));

	/// <summary>
	/// The candidates of the 81 cells, separated by commas, or an empty string if there are none.
	/// </summary>
	public string Candidates =>
		Cells.Cast<SudokuCell>().All(cell => cell.Candidates.Count == 0)
			? ""
			: string.Join(',', Cells.Cast<SudokuCell>().Select(cell => string.Concat(cell.Candidates.Order())));

	/// <summary>
	/// Restores the progress of a loaded puzzle, from <see cref="Digits"/> and <see cref="Candidates"/>.
	/// </summary>
	public void Restore(string digits, string candidates)
	{
		var candidatesByCell = candidates.Split(',');
		for (var i = 0; i < Cells.Length; i++)
		{
			var cell = Cells[i / Size, i % Size];
			cell.Value = digits[i] == '0' ? null : digits[i] - '0';
			if (candidates != "")
				cell.Candidates.UnionWith(candidatesByCell[i].Select(digit => digit - '0'));
		}
	}

	/// <summary>
	/// Whether every cell holds the right digit.
	/// </summary>
	public bool IsSolved => Cells.Cast<SudokuCell>().Select(cell => cell.Value ?? 0).SequenceEqual(solution);

	/// <summary>
	/// The right digit for a cell, once a puzzle is loaded.
	/// </summary>
	public int SolutionAt(Position position) => solution[position.Row * Size + position.Column];

	/// <summary>
	/// Adds a candidate to a cell, or removes it if it is already there.
	/// </summary>
	public void ToggleCandidate(int row, int column, int digit)
	{
		SaveState();
		var candidates = Cells[row, column].Candidates;
		if (!candidates.Remove(digit))
			candidates.Add(digit);
	}

	/// <summary>
	/// Sets the value of a cell and removes it from the candidates of the same row, column and box.
	/// Erases the value if the cell already holds this digit.
	/// </summary>
	public void ToggleValue(int row, int column, int digit)
	{
		SaveState();
		var cell = Cells[row, column];
		cell.Candidates.Clear();
		if (cell.Value == digit)
		{
			cell.Value = null;
			return;
		}

		Place(row, column, digit);
	}

	void Place(int row, int column, int digit)
	{
		Cells[row, column].Value = digit;
		Cells[row, column].Candidates.Clear();
		for (var otherRow = 0; otherRow < Size; otherRow++)
		{
			for (var otherColumn = 0; otherColumn < Size; otherColumn++)
			{
				if (ShareUnit(row, column, otherRow, otherColumn))
					Cells[otherRow, otherColumn].Candidates.Remove(digit);
			}
		}
		DigitPlaced?.Invoke(new Position(row, column));
	}

	/// <summary>
	/// The number of times that a digit still has to be placed.
	/// </summary>
	public int RemainingCount(int digit) =>
		Math.Max(0, Size - Cells.Cast<SudokuCell>().Count(cell => cell.Value == digit));

	/// <summary>
	/// Whether a digit is in every row, column and box, without duplicates.
	/// </summary>
	public bool IsComplete(int digit) =>
		Unit.All.All(unit => unit.Cells.Count(cell => this[cell].Value == digit) == 1);

	/// <summary>
	/// Whether a row, column or box is full, without duplicates.
	/// </summary>
	public bool IsComplete(Unit unit) =>
		unit.Cells.Select(cell => this[cell].Value).OfType<int>().Distinct().Count() == Size;

	/// <summary>
	/// Applies a step found by the solver.
	/// </summary>
	public void Apply(Step step)
	{
		SaveState();
		foreach (var position in step.CellsToRefill)
			this[position].Value = null;
		foreach (var position in step.CellsToRefill)
			FillCandidates(position.Row, position.Column);

		foreach (var (position, digit) in step.Eliminations)
			this[position].Candidates.Remove(digit);

		if (step.Placement is var ((row, column), placedDigit))
			Place(row, column, placedDigit);
	}

	/// <summary>
	/// Fills every empty cell with the digits missing from its row, column and box.
	/// </summary>
	public void FillCandidates()
	{
		SaveState();
		for (var row = 0; row < Size; row++)
			for (var column = 0; column < Size; column++)
				FillCandidates(row, column);
	}

	void FillCandidates(int row, int column)
	{
		var cell = Cells[row, column];
		cell.Candidates.Clear();
		if (cell.Value is not null)
			return;

		for (var digit = 1; digit <= Size; digit++)
		{
			if (!IsUsedByPeer(row, column, digit))
				cell.Candidates.Add(digit);
		}
	}

	/// <summary>
	/// Whether the grid only holds the given digits.
	/// </summary>
	public bool IsUntouched =>
		Cells.Cast<SudokuCell>().All(cell => (cell.IsGiven || cell.Value is null) && cell.Candidates.Count == 0);

	/// <summary>
	/// Erases everything except the given digits. It counts as a change, so it can be reverted.
	/// </summary>
	public void Restart()
	{
		SaveState();
		foreach (var cell in Cells)
		{
			if (!cell.IsGiven)
				cell.Value = null;
			cell.Candidates.Clear();
		}
	}

	/// <summary>
	/// Reverts the last change, if any.
	/// </summary>
	public void Undo()
	{
		if (!history.TryPop(out var state))
			return;

		for (var i = 0; i < Cells.Length; i++)
		{
			var cell = Cells[i / Size, i % Size];
			cell.Value = state[i].Value;
			cell.Candidates.Clear();
			cell.Candidates.UnionWith(state[i].Candidates);
		}
	}

	void SaveState() =>
		history.Push(Cells.Cast<SudokuCell>().Select(cell => (cell.Value, cell.Candidates.ToArray())).ToArray());

	/// <summary>
	/// Whether another cell of the same row, column or box holds the same value.
	/// </summary>
	public bool HasConflict(int row, int column) =>
		Cells[row, column].Value is int value && IsUsedByPeer(row, column, value);

	/// <summary>
	/// Whether another cell of the same row, column or box holds the digit.
	/// </summary>
	public bool IsUsedByPeer(int row, int column, int digit)
	{
		for (var otherRow = 0; otherRow < Size; otherRow++)
		{
			for (var otherColumn = 0; otherColumn < Size; otherColumn++)
			{
				if ((otherRow, otherColumn) != (row, column)
					&& Cells[otherRow, otherColumn].Value == digit
					&& ShareUnit(row, column, otherRow, otherColumn))
					return true;
			}
		}
		return false;
	}

	/// <summary>
	/// Whether two cells are in the same row, column or box.
	/// </summary>
	public static bool ShareUnit(int row, int column, int otherRow, int otherColumn) =>
		row == otherRow
		|| column == otherColumn
		|| (row / 3 == otherRow / 3 && column / 3 == otherColumn / 3);
}
