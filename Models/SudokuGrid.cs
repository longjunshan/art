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
}
