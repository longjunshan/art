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
