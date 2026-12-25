namespace Art.Models;

public class SudokuGrid
{
	public const int Size = 9;

	/// <summary>
	/// The cells, indexed by zero-based row and column.
	/// </summary>
	public SudokuCell[,] Cells { get; } = new SudokuCell[Size, Size];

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
	}

	/// <summary>
	/// Whether another cell of the same row, column or box holds the same value.
	/// </summary>
	public bool HasConflict(int row, int column)
	{
		var value = Cells[row, column].Value;
		if (value is null)
			return false;

		for (var otherRow = 0; otherRow < Size; otherRow++)
		{
			for (var otherColumn = 0; otherColumn < Size; otherColumn++)
			{
				if ((otherRow, otherColumn) != (row, column)
					&& Cells[otherRow, otherColumn].Value == value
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
