using Art.Models;
using Font = Microsoft.Maui.Graphics.Font;

namespace Art;

public class SudokuGridDrawable(SudokuGrid grid) : IDrawable
{
	static readonly Color SelectedDigitColor = Color.FromArgb("#CCE7EA");
	static readonly Color ErrorColor = Color.FromArgb("#D32F2F");

	// Android identifies a font by its file name, Apple platforms by its PostScript name.
	static readonly Font RegularFont = new(OperatingSystem.IsAndroid() ? "OpenSans-Regular.ttf" : "OpenSans-Regular");
	static readonly Font BoldFont = new(OperatingSystem.IsAndroid() ? "OpenSans-Semibold.ttf" : "OpenSans-SemiBold");

	public int? SelectedDigit { get; set; }

	public (int Row, int Column)? SelectedCell { get; set; }

	public void Draw(ICanvas canvas, RectF dirtyRect)
	{
		var cellSize = dirtyRect.Width / SudokuGrid.Size;

		for (var row = 0; row < SudokuGrid.Size; row++)
		{
			for (var column = 0; column < SudokuGrid.Size; column++)
			{
				canvas.FillColor = BackgroundOf(row, column);
				canvas.FillRectangle(column * cellSize, row * cellSize, cellSize, cellSize);
				DrawCell(canvas, row, column, cellSize);
			}
		}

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

	Color BackgroundOf(int row, int column)
	{
		if (SelectedDigit is not null && grid.Cells[row, column].Value == SelectedDigit)
			return SelectedDigitColor;

		if (SelectedCell is var (selectedRow, selectedColumn)
			&& SudokuGrid.ShareUnit(row, column, selectedRow, selectedColumn))
			return Color.FromArgb("#EEF7F9");

		return Colors.White;
	}

	void DrawCell(ICanvas canvas, int row, int column, float size)
	{
		var cell = grid.Cells[row, column];
		var x = column * size;
		var y = row * size;

		if (cell.Value is int value)
		{
			var hasConflict = grid.HasConflict(row, column);
			canvas.Font = cell.IsGiven ? BoldFont : RegularFont;
			canvas.FontColor = hasConflict ? ErrorColor : Color.FromArgb("#282828");
			canvas.FontSize = size * 0.43f;
			canvas.DrawString(value.ToString(), x, y, size, size, HorizontalAlignment.Center, VerticalAlignment.Center);
			if (hasConflict)
				DrawErrorCross(canvas, x, y, size);
			return;
		}

		// A small margin keeps the candidates away from the grid lines.
		var margin = 0 * size * 0.05f;
		var candidateSize = (size - 2 * margin) / 3;
		canvas.Font = RegularFont;
		canvas.FontColor = Color.FromArgb("#555555");
		canvas.FontSize = size * 0.3f;
		foreach (var digit in cell.Candidates)
		{
			var candidateX = x + margin + (digit - 1) % 3 * candidateSize;
			var candidateY = y + margin + (digit - 1) / 3 * candidateSize;
			if (digit == SelectedDigit)
			{
				canvas.FillColor = SelectedDigitColor;
				canvas.FillRectangle(candidateX, candidateY, candidateSize, candidateSize);
			}
			// The text line is taller than the candidate square, so it gets twice its height to avoid being clipped.
			canvas.DrawString(digit.ToString(), candidateX, candidateY - candidateSize / 2, candidateSize, candidateSize * 2, HorizontalAlignment.Center, VerticalAlignment.Center);
		}
	}

	static void DrawErrorCross(ICanvas canvas, float x, float y, float size)
	{
		// Small cross in the top right corner of the cell.
		var left = x + size * 0.76f;
		var right = x + size * 0.9f;
		var top = y + size * 0.1f;
		var bottom = y + size * 0.24f;

		canvas.StrokeColor = ErrorColor;
		canvas.StrokeSize = size * 0.04f;
		canvas.DrawLine(left, top, right, bottom);
		canvas.DrawLine(left, bottom, right, top);
	}

	static void DrawLines(ICanvas canvas, float position, float length)
	{
		canvas.DrawLine(position, 0, position, length);
		canvas.DrawLine(0, position, length, position);
	}
}
