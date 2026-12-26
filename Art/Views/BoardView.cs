using Art.Drawing;
using Art.Models;
using Art.Solving;

namespace Art.Views;

/// <summary>
/// Shows a grid, reports the cells tapped by the player and plays the reward animations.
/// </summary>
/// <remarks>
/// It doesn't use the gesture recognizers, because Android reports two quick taps on neighboring cells
/// as a double tap on the first one.
/// </remarks>
public class BoardView : Grid
{
	/// <summary>
	/// The longest time between the two taps of a double tap, in milliseconds.
	/// </summary>
	const int DoubleTapDelay = 400;

	readonly GraphicsView boardLayer = new();
	readonly GraphicsView waveLayer = new() { InputTransparent = true };
	readonly SudokuGridDrawable board = new();
	readonly WaveDrawable wave;

	Position touchedCell;
	Position lastTappedCell;
	long? lastTapTime;

	public event EventHandler<CellTap>? CellTapped;

	public BoardView()
	{
		boardLayer.Drawable = board;
		waveLayer.Drawable = wave = new WaveDrawable(board);
		Children.Add(boardLayer);
		Children.Add(waveLayer);

		boardLayer.StartInteraction += (_, e) => touchedCell = PositionAt(e.Touches[0]);
		boardLayer.EndInteraction += (_, e) => OnTouchEnded(PositionAt(e.Touches[0]));
	}

	public int? SelectedDigit
	{
		get => board.SelectedDigit;
		set
		{
			board.SelectedDigit = value;
			boardLayer.Invalidate();
		}
	}

	public Position? SelectedCell
	{
		get => board.SelectedCell;
		set
		{
			board.SelectedCell = value;
			boardLayer.Invalidate();
		}
	}

	/// <summary>
	/// The hint to draw, instead of the usual highlights.
	/// </summary>
	public Step? Hint
	{
		get => board.Hint;
		set
		{
			board.Hint = value;
			boardLayer.Invalidate();
		}
	}

	public void Show(SudokuGrid grid)
	{
		board.Grid = grid;
		grid.Changed += boardLayer.Invalidate;
		boardLayer.Invalidate();
	}

	/// <summary>
	/// Prevents the next tap from being the second one of a double tap.
	/// </summary>
	public void ForgetLastTap() => lastTapTime = null;

	/// <summary>
	/// Plays waves that spread from a cell. Returns false if other waves have replaced them before the end.
	/// </summary>
	public Task<bool> PlayWavesAsync(Position origin, Position[] cells, int waveCount)
	{
		var completion = new TaskCompletionSource<bool>();
		var duration = wave.Start(origin, cells, waveCount);
		var animation = new Animation(
			elapsed =>
			{
				wave.Elapsed = elapsed;
				waveLayer.Invalidate();
			},
			0, duration);
		animation.Commit(this, "Waves", length: (uint)duration, finished: (_, isCancelled) =>
		{
			if (!isCancelled)
			{
				wave.Stop();
				waveLayer.Invalidate();
			}
			completion.SetResult(!isCancelled);
		});
		return completion.Task;
	}

	void OnTouchEnded(Position cell)
	{
		var hasSlidToAnotherCell = cell != touchedCell;
		if (hasSlidToAnotherCell)
			return;

		var now = Environment.TickCount64;
		var isDoubleTap = cell == lastTappedCell && now - lastTapTime < DoubleTapDelay;
		(lastTappedCell, lastTapTime) = (cell, isDoubleTap ? null : now);
		CellTapped?.Invoke(this, new CellTap(cell, isDoubleTap));
	}

	Position PositionAt(PointF point) => BoardGeometry.PositionAt(point, Width / SudokuGrid.Size);
}
