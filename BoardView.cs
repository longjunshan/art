using Art.Models;
using Art.Solving;

namespace Art;

/// <summary>
/// A grid that reports the cells tapped by the player.
/// </summary>
/// <remarks>
/// It doesn't use the gesture recognizers, because Android reports two quick taps on neighboring cells
/// as a double tap on the first one.
/// </remarks>
public class BoardView : GraphicsView
{
	Position touchedCell;

	public event EventHandler<Position>? CellTapped;

	public BoardView()
	{
		StartInteraction += (_, e) => touchedCell = CellAt(e.Touches[0]);
		EndInteraction += (_, e) =>
		{
			// The finger must not slide to another cell.
			if (CellAt(e.Touches[0]) == touchedCell)
				CellTapped?.Invoke(this, touchedCell);
		};
	}

	Position CellAt(PointF point)
	{
		var cellSize = Width / SudokuGrid.Size;
		var row = Math.Clamp((int)(point.Y / cellSize), 0, SudokuGrid.Size - 1);
		var column = Math.Clamp((int)(point.X / cellSize), 0, SudokuGrid.Size - 1);
		return new Position(row, column);
	}
}
