using System.Numerics;
using Art.Models;
using Art.Solving;

namespace Art.Drawing;

public class SudokuGridDrawable : IDrawable
{
	/// <summary>
	/// The size of the digits, relative to the size of a cell.
	/// </summary>
	public const float DigitScale = 0.56f;
	const float CandidateScale = 0.34f;

	public SudokuGrid Grid { get; set; } = new();

	public int? SelectedDigit { get; set; }

	public Position? SelectedCell { get; set; }

	/// <summary>
	/// The hint to draw, instead of the usual highlights.
	/// </summary>
	public Step? Hint { get; set; }

	/// <summary>
	/// The chain drawn by the player, if the grid can have one.
	/// </summary>
	public ChainNote? Chain { get; set; }

	/// <summary>
	/// Whether the player is drawing the chain. The cells where it can go are then highlighted, instead of the selection.
	/// </summary>
	public bool IsEditingChain { get; set; }

	/// <summary>
	/// Whether only the lines of the grid are drawn.
	/// </summary>
	public bool IsContentHidden { get; set; }

	/// <summary>
	/// The digit highlighted in the whole grid: the selected one or, if there is none, the one of the selected cell.
	/// </summary>
	int? HighlightedDigit => SelectedDigit ?? (SelectedCell is Position cell ? Grid[cell].Value : null);

	IReadOnlyList<Candidate> VisibleChain => Hint is null && Chain is { IsVisible: true } ? Chain.Candidates : [];

	public void Draw(ICanvas canvas, RectF dirtyRect)
	{
		var cellSize = dirtyRect.Width / SudokuGrid.Size;
		if (IsContentHidden)
		{
			DrawBorders(canvas, cellSize);
			return;
		}

		DrawBackgrounds(canvas, cellSize);
		DrawCells(canvas, cellSize);
		DrawBorders(canvas, cellSize);
		if (Settings.IsCellFirst && Hint is null && !IsEditingChain && SelectedCell is Position selectedCell)
			DrawFrame(canvas, selectedCell, cellSize);
		if (Hint is not null)
			DrawChain(canvas, Hint.Chain, Palette.Current.PrimaryText, isStrong: index => index % 2 == 0, cellSize);

		var chain = VisibleChain;
		DrawChain(canvas, chain, Palette.Current.Note, isStrong: index => Links.AreStronglyLinked(Grid, chain[index], chain[index + 1]), cellSize);
	}

	public Color BackgroundOf(Position position)
	{
		if (Hint is not null)
			return Hint.Cells.Contains(position) ? Palette.Current.PrimaryPale : Palette.Current.Background;

		if (IsEditingChain)
			return Chain?.CanContinueTo(position) == true ? Palette.Current.NotePale : Palette.Current.Background;

		if (IsHighlighted(position))
			return Palette.Current.PrimaryLight;

		return SelectedCell?.SharesUnitWith(position) == true ? Palette.Current.PrimaryPale : Palette.Current.Background;
	}

	/// <summary>
	/// Returns the color that tells the given digits from those entered by the player.
	/// </summary>
	public Color DigitColorOf(Position position) =>
		Grid[position].IsGiven ? Palette.Current.Ink : Palette.Current.PrimaryText;

	public IFont DigitFontOf(Position position) => Grid[position].IsGiven ? AppFonts.Bold : AppFonts.Semibold;

	bool IsHighlighted(Position position)
	{
		var hasHighlightedDigit = HighlightedDigit is not null && Grid[position].Value == HighlightedDigit;
		return Hint is null && !IsEditingChain && (position == SelectedCell || hasHighlightedDigit);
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
		// The cells that use the same font are drawn together, because changing the font is slow on Android.
		foreach (var position in Position.All.OrderBy(position => Grid[position].IsEmpty).ThenBy(position => Grid[position].IsGiven))
		{
			if (Grid[position].Value is int value)
				DrawValue(canvas, position, value, cellSize);
			else
				DrawCandidates(canvas, position, cellSize);
		}
	}

	void DrawValue(ICanvas canvas, Position position, int value, float cellSize)
	{
		var bounds = BoardGeometry.BoundsOf(position, cellSize);
		var isWrong = Grid.HasConflict(position) || Hint?.CellsToRefill.Contains(position) == true;

		var color = isWrong ? Palette.Current.Error : DigitColorOf(position);
		canvas.DrawDigit(value, bounds, DigitFontOf(position), cellSize * DigitScale, color);
		if (isWrong)
			DrawErrorCross(canvas, bounds);
	}

	void DrawCandidates(ICanvas canvas, Position position, float cellSize)
	{
		foreach (var candidate in Grid.CandidatesIn([position]))
		{
			var bounds = BoardGeometry.BoundsOf(candidate, cellSize);
			var isInChain = VisibleChain.Contains(candidate);
			var (textColor, highlightColor) =
				Hint is not null ? HintColorsOf(candidate, Hint)
				: isInChain ? ChainColorsOf(candidate)
				: SelectionColorsOf(candidate);
			if (highlightColor is not null)
			{
				canvas.FillColor = highlightColor;
				if (Hint is not null || isInChain)
					canvas.FillEllipse(bounds);
				else
					canvas.FillRectangle(bounds);
			}

			canvas.DrawDigit(candidate.Digit, bounds, AppFonts.Regular, cellSize * CandidateScale, textColor);
		}
	}

	(Color Text, Color? Highlight) SelectionColorsOf(Candidate candidate) =>
		candidate.Digit == HighlightedDigit && !IsEditingChain ? (Palette.Current.PrimaryText, Palette.Current.CandidateHighlight) : (Palette.Current.SecondaryText, null);

	(Color Text, Color? Highlight) ChainColorsOf(Candidate candidate) =>
		candidate == VisibleChain[0] || candidate == VisibleChain[^1] ? (Colors.White, Palette.Current.Note) : (Palette.Current.SecondaryText, Palette.Current.NoteLight);

	static (Color Text, Color? Highlight) HintColorsOf(Candidate candidate, Step hint) =>
		hint.Eliminations.Contains(candidate) ? (Colors.White, Palette.Current.Error)
		: hint.Pattern.Contains(candidate) ? (Colors.White, Palette.Current.PrimaryDark)
		: hint.Chain.Contains(candidate) ? (Palette.Current.SecondaryText, Palette.Current.PrimaryLight)
		: (Palette.Current.SecondaryText, null);

	static void DrawBorders(ICanvas canvas, float cellSize)
	{
		canvas.StrokeColor = Palette.Current.ThinLine;
		canvas.StrokeSize = 1;
		for (var i = 1; i < SudokuGrid.Size; i++)
			DrawLines(canvas, i, cellSize);

		canvas.StrokeColor = Palette.Current.ThickLine;
		for (var i = 0; i <= SudokuGrid.Size; i += 3)
		{
			// Half of the outer lines falls outside the view, so they are drawn twice as thick.
			canvas.StrokeSize = i % SudokuGrid.Size == 0 ? 4 : 2;
			DrawLines(canvas, i, cellSize);
		}
	}

	/// <summary>
	/// Draws a frame inside a cell, to show where the next digit goes.
	/// </summary>
	static void DrawFrame(ICanvas canvas, Position position, float cellSize)
	{
		canvas.StrokeColor = Palette.Current.PrimaryDark;
		canvas.StrokeSize = cellSize * 0.05f;
		canvas.DrawRectangle(BoardGeometry.BoundsOf(position, cellSize).Inflate(-cellSize * 0.03f, -cellSize * 0.03f));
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
	static void DrawChain(ICanvas canvas, IReadOnlyList<Candidate> chain, Color color, Func<int, bool> isStrong, float cellSize)
	{
		canvas.StrokeColor = color;
		canvas.StrokeSize = cellSize * 0.04f;
		for (var i = 0; i < chain.Count - 1; i++)
		{
			canvas.StrokeDashPattern = isStrong(i) ? null : [2, 2];
			DrawLink(canvas, chain[i], chain[i + 1], cellSize);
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

		canvas.StrokeColor = Palette.Current.Error;
		canvas.StrokeSize = cell.Width * 0.04f;
		canvas.DrawLine(left, top, right, bottom);
		canvas.DrawLine(left, bottom, right, top);
	}
}
