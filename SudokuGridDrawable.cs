using Art.Models;
using Art.Solving;
using Font = Microsoft.Maui.Graphics.Font;

namespace Art;

public class SudokuGridDrawable(SudokuGrid grid) : IDrawable
{
	static readonly Color SelectedDigitColor = Color.FromArgb("#CCE7EA");
	static readonly Color ErrorColor = Color.FromArgb("#D32F2F");
	static readonly Color PatternColor = Color.FromArgb("#2F7F8A");

	// Android identifies a font by its file name, Apple platforms by its PostScript name.
	static readonly Font RegularFont = new(OperatingSystem.IsAndroid() ? "OpenSans-Regular.ttf" : "OpenSans-Regular");
	static readonly Font BoldFont = new(OperatingSystem.IsAndroid() ? "OpenSans-Semibold.ttf" : "OpenSans-SemiBold");

	public int? SelectedDigit { get; set; }

	public (int Row, int Column)? SelectedCell { get; set; }

	/// <summary>
	/// The hint to draw, instead of the usual highlights.
	/// </summary>
	public Step? Step { get; set; }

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

		if (Step is not null)
			DrawChain(canvas, Step.Chain, cellSize);
	}

	Color BackgroundOf(int row, int column)
	{
		if (Step is not null)
			return Step.Cells.Contains(new Position(row, column)) ? Color.FromArgb("#EEF7F9") : Colors.White;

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
			var hasConflict = grid.HasConflict(row, column) || Step?.CellsToRefill.Contains(new Position(row, column)) == true;
			canvas.Font = cell.IsGiven ? BoldFont : RegularFont;
			canvas.FontColor = hasConflict ? ErrorColor : Color.FromArgb("#282828");
			canvas.FontSize = size * 0.43f;
			canvas.DrawString(value.ToString(), x, y, size, size, HorizontalAlignment.Center, VerticalAlignment.Center);
			if (hasConflict)
				DrawErrorCross(canvas, x, y, size);
			return;
		}

		foreach (var digit in cell.Candidates)
			DrawCandidate(canvas, new Candidate(new Position(row, column), digit), size);
	}

	void DrawCandidate(ICanvas canvas, Candidate candidate, float cellSize)
	{
		var bounds = BoundsOf(candidate, cellSize);
		var fillColor = Step is null && candidate.Digit == SelectedDigit ? SelectedDigitColor
			: Step is null ? null
			: Step.Eliminations.Contains(candidate) ? ErrorColor
			: Step.Pattern.Contains(candidate) ? PatternColor
			: Step.Chain.Contains(candidate) ? SelectedDigitColor
			: null;

		canvas.FontColor = fillColor == ErrorColor || fillColor == PatternColor ? Colors.White : Color.FromArgb("#555555");
		if (fillColor is not null)
		{
			canvas.FillColor = fillColor;
			if (Step is null)
				canvas.FillRectangle(bounds);
			else
				canvas.FillEllipse(bounds);
		}

		// The text line is taller than the candidate square, so it gets twice its height to avoid being clipped.
		canvas.Font = RegularFont;
		canvas.FontSize = cellSize * 0.3f;
		canvas.DrawString(candidate.Digit.ToString(), bounds.X, bounds.Y - bounds.Height / 2, bounds.Width, bounds.Height * 2, HorizontalAlignment.Center, VerticalAlignment.Center);
	}

	static RectF BoundsOf(Candidate candidate, float cellSize)
	{
		var ((row, column), digit) = candidate;
		var size = cellSize / 3;
		return new RectF(column * cellSize + (digit - 1) % 3 * size, row * cellSize + (digit - 1) / 3 * size, size, size);
	}

	/// <summary>
	/// Draws the links of a chain: solid when strong, dashed when weak.
	/// </summary>
	static void DrawChain(ICanvas canvas, Candidate[] chain, float cellSize)
	{
		canvas.StrokeColor = PatternColor;
		canvas.StrokeSize = cellSize * 0.04f;
		for (var i = 1; i < chain.Length; i++)
		{
			var start = BoundsOf(chain[i - 1], cellSize);
			var end = BoundsOf(chain[i], cellSize);
			var (deltaX, deltaY) = (end.Center.X - start.Center.X, end.Center.Y - start.Center.Y);
			var length = MathF.Sqrt(deltaX * deltaX + deltaY * deltaY);

			// The line stops at the edge of the circles drawn around the candidates.
			var (offsetX, offsetY) = (deltaX / length * start.Width / 2, deltaY / length * start.Width / 2);
			var path = new PathF(start.Center.X + offsetX, start.Center.Y + offsetY);

			// Slightly curved, to avoid crossing out the digits of the same row or column,
			// and always towards the center of the grid so that the line stays inside.
			var (middleX, middleY) = ((start.Center.X + end.Center.X) / 2, (start.Center.Y + end.Center.Y) / 2);
			var gridCenter = cellSize * SudokuGrid.Size / 2;
			var bend = MathF.Min(0.2f, cellSize * 0.5f / length);
			if (deltaX * (gridCenter - middleY) < deltaY * (gridCenter - middleX))
				bend = -bend;
			path.QuadTo(middleX - deltaY * bend, middleY + deltaX * bend, end.Center.X - offsetX, end.Center.Y - offsetY);
			canvas.StrokeDashPattern = i % 2 == 0 ? [2, 2] : null;
			canvas.DrawPath(path);
		}
		canvas.StrokeDashPattern = null;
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
