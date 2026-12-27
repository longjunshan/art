using Art.Models;

namespace Art.Drawing;

/// <summary>
/// Draws a wave that spreads from the last digit placed, to reward the player.
/// It is drawn above the grid, so that only the cells of the wave have to be redrawn.
/// </summary>
public class WaveDrawable(SudokuGridDrawable board) : IDrawable
{
	/// <summary>
	/// The time, in milliseconds, that the wave takes to reach the next cell.
	/// </summary>
	const float DelayPerCell = 60;

	/// <summary>
	/// The time, in milliseconds, that the wave takes to pass through a cell.
	/// </summary>
	const float CellDuration = 450;

	/// <summary>
	/// The distance between two cells revealed one after the other, whatever their positions.
	/// </summary>
	const float RevealDistance = 1.7f;

	const float FirstHue = 0.52f;
	const float LastHue = 0.12f;

	/// <summary>
	/// The difference of hue between two successive waves.
	/// </summary>
	const float HueShiftPerWave = 0.36f;

	(Position Position, float Distance)[] cells = [];
	int waveCount;
	bool isReveal;

	/// <summary>
	/// The time since the start of the wave, in milliseconds.
	/// </summary>
	public double Elapsed { get; set; }

	/// <summary>
	/// Prepares a wave through the cells and returns its duration in milliseconds.
	/// </summary>
	public double Start(Position origin, IEnumerable<Position> positions, int waveCount)
	{
		// The given digits are drawn together, because changing the font is slow.
		cells = [.. positions.OrderBy(position => board.Grid[position].IsGiven).Select(position => (position, DistanceBetween(origin, position)))];
		return Start(waveCount, isReveal: false);
	}

	/// <summary>
	/// Prepares a wave that goes from cell to cell and shows their digits, hidden until then. Returns its duration in milliseconds.
	/// </summary>
	public double StartReveal(IEnumerable<Position> positions)
	{
		cells = [.. positions.Select((position, index) => (position, index * RevealDistance))];
		return Start(waveCount: 1, isReveal: true);
	}

	double Start(int waveCount, bool isReveal)
	{
		(this.waveCount, this.isReveal) = (waveCount, isReveal);
		Elapsed = 0;
		return cells.Max(cell => cell.Distance) * DelayPerCell + waveCount * CellDuration;
	}

	public void Stop() => cells = [];

	public void Draw(ICanvas canvas, RectF dirtyRect)
	{
		if (cells.Length == 0)
			return;

		var cellSize = dirtyRect.Width / SudokuGrid.Size;
		var maxDistance = cells.Max(cell => cell.Distance);
		foreach (var (position, distance) in cells)
		{
			var progress = (float)(Elapsed - distance * DelayPerCell) / CellDuration;
			if (progress <= 0 && isReveal)
				DrawBackground(canvas, position, cellSize, board.BackgroundOf(position));
			if (progress <= 0 || progress >= waveCount)
				continue;

			// 0 when the wave arrives and leaves, 1 when it is at its highest.
			var height = MathF.Sin(progress % 1 * MathF.PI);
			var hue = FirstHue + (LastHue - FirstHue) * distance / MathF.Max(1, maxDistance);
			var color = Color.FromHsla((hue + (int)progress * HueShiftPerWave) % 1, 0.65, 0.55);
			DrawCell(canvas, position, cellSize, color, height);
		}
	}

	void DrawCell(ICanvas canvas, Position position, float cellSize, Color waveColor, float waveHeight)
	{
		DrawBackground(canvas, position, cellSize, Blend(board.BackgroundOf(position), waveColor, waveHeight));
		if (board.Grid[position].Value is not int value)
			return;

		// The digit turns white late and quickly, to stay readable on the intermediate colors.
		canvas.FontColor = Blend(board.DigitColorOf(position), Colors.White, Math.Clamp((waveHeight - 0.6f) * 5, 0, 1));
		var fontSize = cellSize * SudokuGridDrawable.DigitScale * (1 + 0.4f * waveHeight);
		canvas.DrawDigit(value, BoardGeometry.BoundsOf(position, cellSize), board.DigitFontOf(position), fontSize);
	}

	static void DrawBackground(ICanvas canvas, Position position, float cellSize, Color color)
	{
		canvas.FillColor = color;
		canvas.FillRectangle(BoardGeometry.BoundsOf(position, cellSize).Inflate(-1, -1));
	}

	static float DistanceBetween(Position first, Position second)
	{
		var (rows, columns) = (first.Row - second.Row, first.Column - second.Column);
		return MathF.Sqrt(rows * rows + columns * columns);
	}

	static Color Blend(Color from, Color to, float amount) =>
		new(from.Red + (to.Red - from.Red) * amount, from.Green + (to.Green - from.Green) * amount, from.Blue + (to.Blue - from.Blue) * amount);
}
