using Art.Models;

namespace Art.Drawing;

/// <summary>
/// Converts between the cells of the grid and their place on the screen.
/// </summary>
static class BoardGeometry
{
	public static RectF BoundsOf(Position position, float cellSize) =>
		new(position.Column * cellSize, position.Row * cellSize, cellSize, cellSize);

	/// <summary>
	/// Returns the place of a candidate, among the 3 rows and 3 columns that divide its cell.
	/// </summary>
	public static RectF BoundsOf(Candidate candidate, float cellSize)
	{
		var cell = BoundsOf(candidate.Position, cellSize);
		var size = cellSize / 3;
		var (row, column) = Math.DivRem(candidate.Digit - 1, 3);
		return new RectF(cell.X + column * size, cell.Y + row * size, size, size);
	}

	public static Position PositionAt(PointF point, double cellSize) =>
		new(IndexAt(point.Y, cellSize), IndexAt(point.X, cellSize));

	static int IndexAt(float coordinate, double cellSize) =>
		Math.Clamp((int)(coordinate / cellSize), 0, SudokuGrid.Size - 1);
}
