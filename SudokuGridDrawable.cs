using Art.Models;

namespace Art;

public class SudokuGridDrawable(SudokuGrid grid) : IDrawable
{
	public void Draw(ICanvas canvas, RectF dirtyRect)
	{
		var cellSize = dirtyRect.Width / SudokuGrid.Size;

		for (var row = 0; row < SudokuGrid.Size; row++)
			for (var column = 0; column < SudokuGrid.Size; column++)
				DrawCell(canvas, grid.Cells[row, column], column * cellSize, row * cellSize, cellSize);

		canvas.StrokeColor = Color.FromArgb("#BABABA");
		canvas.StrokeSize = 1;
		for (var i = 1; i < SudokuGrid.Size; i++)
			DrawLines(canvas, i * cellSize, dirtyRect.Width);

		canvas.StrokeColor = Color.FromArgb("#282828");
		for (var i = 0; i <= SudokuGrid.Size; i += 3)
		{
			// Half of the outer lines falls outside the view, so they are drawn twice as thick.
			canvas.StrokeSize = i % SudokuGrid.Size == 0 ? 4 : 2;
			DrawLines(canvas, i * cellSize, dirtyRect.Width);
		}
	}

	static void DrawCell(ICanvas canvas, SudokuCell cell, float x, float y, float size)
	{
		if (cell.Value is int value)
		{
			canvas.Font = Microsoft.Maui.Graphics.Font.DefaultBold;
			canvas.FontColor = Color.FromArgb("#282828");
			canvas.FontSize = size * 0.43f;
			canvas.DrawString(value.ToString(), x, y, size, size, HorizontalAlignment.Center, VerticalAlignment.Center);
			return;
		}

		var candidateSize = size / 3;
		canvas.Font = Microsoft.Maui.Graphics.Font.Default;
		canvas.FontColor = Color.FromArgb("#777777");
		canvas.FontSize = size * 0.2f;
		foreach (var digit in cell.Candidates)
		{
			var candidateX = x + (digit - 1) % 3 * candidateSize;
			var candidateY = y + (digit - 1) / 3 * candidateSize;
			canvas.DrawString(digit.ToString(), candidateX, candidateY, candidateSize, candidateSize, HorizontalAlignment.Center, VerticalAlignment.Center);
		}
	}

	static void DrawLines(ICanvas canvas, float position, float length)
	{
		canvas.DrawLine(position, 0, position, length);
		canvas.DrawLine(0, position, length, position);
	}
}
