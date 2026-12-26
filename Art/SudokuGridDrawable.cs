using System.Numerics;
using Art.Models;
using Art.Solving;

namespace Art;

public class SudokuGridDrawable(SudokuGrid grid) : IDrawable
{
	public const float DigitScale = 0.43f;
	const float CandidateScale = 0.3f;

	public static Color DigitColor { get; } = Color.FromArgb("#282828");

	static readonly Color CandidateColor = Color.FromArgb("#555555");
	static readonly Color ThinLineColor = Color.FromArgb("#BABABA");
	static readonly Color SelectedDigitColor = Color.FromArgb("#CCE7EA");
	static readonly Color SelectedUnitColor = Color.FromArgb("#EEF7F9");
	static readonly Color ErrorColor = Color.FromArgb("#D32F2F");
	static readonly Color PatternColor = Color.FromArgb("#2F7F8A");

	public int? SelectedDigit { get; set; }

	public Position? SelectedCell { get; set; }

	/// <summary>
	/// The hint to draw, instead of the usual highlights.
	/// </summary>
	public Step? Step { get; set; }

	public void Draw(ICanvas canvas, RectF dirtyRect)
	{
		var cellSize = dirtyRect.Width / SudokuGrid.Size;

		DrawBackgrounds(canvas, cellSize);
		DrawCells(canvas, cellSize);
		DrawBorders(canvas, cellSize);
		if (Step is not null)
			DrawChain(canvas, Step.Chain, cellSize);
	}

	public Color BackgroundOf(Position position)
	{
		if (Step is not null)
			return Step.Cells.Contains(position) ? SelectedUnitColor : Colors.White;

		if (SelectedDigit is not null && grid[position].Value == SelectedDigit)
			return SelectedDigitColor;

		return SelectedCell?.SharesUnitWith(position) == true ? SelectedUnitColor : Colors.White;
	}

	void DrawBackgrounds(ICanvas canvas, float cellSize)
	{
		foreach (var position in Position.All)
		{
			canvas.FillColor = BackgroundOf(position);
			canvas.FillRectangle(BoardGeometry.BoundsOf(position, cellSize));
		}
	}

	void DrawCells(ICanvas canvas, float cellSize)
	{
		// The given digits are drawn together, because changing the font is slow on Android.
		foreach (var position in Position.All.OrderByDescending(position => grid[position].IsGiven))
		{
			if (grid[position].Value is int value)
				DrawValue(canvas, position, value, cellSize);
			else
				DrawCandidates(canvas, position, cellSize);
		}
	}

	void DrawValue(ICanvas canvas, Position position, int value, float cellSize)
	{
		var bounds = BoardGeometry.BoundsOf(position, cellSize);
		var isWrong = grid.HasConflict(position) || Step?.CellsToRefill.Contains(position) == true;

		canvas.FontColor = isWrong ? ErrorColor : DigitColor;
		canvas.DrawDigit(value, bounds, grid[position].IsGiven ? AppFonts.Bold : AppFonts.Regular, cellSize * DigitScale);
		if (isWrong)
			DrawErrorCross(canvas, bounds);
	}

	void DrawCandidates(ICanvas canvas, Position position, float cellSize)
	{
		foreach (var candidate in grid.CandidatesIn([position]))
		{
			var bounds = BoardGeometry.BoundsOf(candidate, cellSize);
			var highlightColor = Step is null ? SelectionColorOf(candidate) : HintColorOf(candidate, Step);
			if (highlightColor is not null)
			{
				canvas.FillColor = highlightColor;
				if (Step is null)
					canvas.FillRectangle(bounds);
				else
					canvas.FillEllipse(bounds);
			}

			var isOnDarkBackground = highlightColor == ErrorColor || highlightColor == PatternColor;
			canvas.FontColor = isOnDarkBackground ? Colors.White : CandidateColor;
			canvas.DrawDigit(candidate.Digit, bounds, AppFonts.Regular, cellSize * CandidateScale);
		}
	}

	Color? SelectionColorOf(Candidate candidate) =>
		candidate.Digit == SelectedDigit ? SelectedDigitColor : null;

	static Color? HintColorOf(Candidate candidate, Step step) =>
		step.Eliminations.Contains(candidate) ? ErrorColor
		: step.Pattern.Contains(candidate) ? PatternColor
		: step.Chain.Contains(candidate) ? SelectedDigitColor
		: null;

	static void DrawBorders(ICanvas canvas, float cellSize)
	{
		canvas.StrokeColor = ThinLineColor;
		canvas.StrokeSize = 1;
		for (var i = 1; i < SudokuGrid.Size; i++)
			DrawLines(canvas, i, cellSize);

		canvas.StrokeColor = DigitColor;
		for (var i = 0; i <= SudokuGrid.Size; i += 3)
		{
			// Half of the outer lines falls outside the view, so they are drawn twice as thick.
			canvas.StrokeSize = i % SudokuGrid.Size == 0 ? 4 : 2;
			DrawLines(canvas, i, cellSize);
		}
	}

	/// <summary>
	/// Draws the vertical and the horizontal lines that follow the given number of cells.
	/// </summary>
	static void DrawLines(ICanvas canvas, int cellCount, float cellSize)
	{
		var (offset, length) = (cellCount * cellSize, SudokuGrid.Size * cellSize);
		canvas.DrawLine(offset, 0, offset, length);
		canvas.DrawLine(0, offset, length, offset);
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
			var isStrong = i % 2 == 1;
			canvas.StrokeDashPattern = isStrong ? null : [2, 2];
			DrawLink(canvas, chain[i - 1], chain[i], cellSize);
		}
		canvas.StrokeDashPattern = null;
	}

	static void DrawLink(ICanvas canvas, Candidate first, Candidate second, float cellSize)
	{
		var (start, end) = (CenterOf(first, cellSize), CenterOf(second, cellSize));
		var (middle, length) = ((start + end) / 2, Vector2.Distance(start, end));
		var direction = (end - start) / length;

		// Slightly curved, to avoid crossing out the digits of the same row or column,
		// and always towards the center of the grid so that the line stays inside.
		var bend = new Vector2(-direction.Y, direction.X) * MathF.Min(length * 0.2f, cellSize * 0.5f);
		var gridCenter = new Vector2(cellSize * SudokuGrid.Size / 2);
		if (Vector2.Dot(bend, gridCenter - middle) < 0)
			bend = -bend;

		// The line stops at the edge of the circles drawn around the candidates.
		var circleRadius = cellSize / 6;
		var path = new PathF((PointF)(start + direction * circleRadius));
		path.QuadTo((PointF)(middle + bend), (PointF)(end - direction * circleRadius));
		canvas.DrawPath(path);
	}

	static Vector2 CenterOf(Candidate candidate, float cellSize) =>
		(Vector2)BoardGeometry.BoundsOf(candidate, cellSize).Center;

	/// <summary>
	/// Draws a small cross in the top right corner of a cell.
	/// </summary>
	static void DrawErrorCross(ICanvas canvas, RectF cell)
	{
		var (left, right) = (cell.X + cell.Width * 0.76f, cell.X + cell.Width * 0.9f);
		var (top, bottom) = (cell.Y + cell.Height * 0.1f, cell.Y + cell.Height * 0.24f);

		canvas.StrokeColor = ErrorColor;
		canvas.StrokeSize = cell.Width * 0.04f;
		canvas.DrawLine(left, top, right, bottom);
		canvas.DrawLine(left, bottom, right, top);
	}
}
