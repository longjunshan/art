using Art.Models;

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
		StartInteraction += (_, e) => touchedCell = PositionAt(e.Touches[0]);
		EndInteraction += (_, e) =>
		{
			// The finger must not slide to another cell.
			if (PositionAt(e.Touches[0]) == touchedCell)
				CellTapped?.Invoke(this, touchedCell);
		};
	}

	Position PositionAt(PointF point) => BoardGeometry.PositionAt(point, Width / SudokuGrid.Size);
}
