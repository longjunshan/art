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

	static readonly TimeSpan HoldDuration = TimeSpan.FromMilliseconds(500);

	readonly GraphicsView boardLayer = new();
	readonly GraphicsView waveLayer = new() { InputTransparent = true };
	readonly SudokuGridDrawable board = new();
	readonly WaveDrawable wave;
	int waveNumber;

	PointF touchedPoint;
	Position touchedCell;
	Position lastTappedCell;
	long? lastTapTime;

	readonly IDispatcherTimer holdTimer;
	bool isHeld;

	public event EventHandler<CellTap>? CellTapped;

	/// <summary>
	/// Raised with the nearest candidate, when the player keeps their finger on a cell.
	/// </summary>
	public event EventHandler<Candidate>? CandidateHeld;

	public BoardView()
	{
		boardLayer.Drawable = board;
		waveLayer.Drawable = wave = new WaveDrawable(board);
		Children.Add(boardLayer);
		Children.Add(waveLayer);

		Application.Current!.RequestedThemeChanged += OnThemeChanged;

		holdTimer = Dispatcher.CreateTimer();
		holdTimer.Interval = HoldDuration;
		holdTimer.IsRepeating = false;
		holdTimer.Tick += (_, _) => OnHeld();

		boardLayer.StartInteraction += (_, e) => OnTouchStarted(e.Touches[0]);
		boardLayer.DragInteraction += (_, e) => OnTouchMoved(PositionAt(e.Touches[0]));
		boardLayer.EndInteraction += (_, e) => OnTouchEnded(PositionAt(e.Touches[0]));
		boardLayer.CancelInteraction += (_, _) => holdTimer.Stop();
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

	public bool IsEditingChain
	{
		get => board.IsEditingChain;
		set
		{
			board.IsEditingChain = value;
			boardLayer.Invalidate();
		}
	}

	/// <summary>
	/// Whether the grid is empty and can't be used, because the game is on pause.
	/// </summary>
	public bool IsContentHidden
	{
		get => board.IsContentHidden;
		set
		{
			board.IsContentHidden = InputTransparent = value;
			waveLayer.IsVisible = !value;
			holdTimer.Stop();
			boardLayer.Invalidate();
		}
	}

	public void Show(SudokuGrid grid, ChainNote? chain = null)
	{
		(board.Grid, board.Chain) = (grid, chain);
		grid.Changed += boardLayer.Invalidate;
		if (chain is not null)
			chain.Changed += boardLayer.Invalidate;
		boardLayer.Invalidate();
	}

	/// <summary>
	/// Draws the grid again, after a change of the settings.
	/// </summary>
	public void Refresh() => boardLayer.Invalidate();

	/// <summary>
	/// Prevents the next tap from being the second one of a double tap.
	/// </summary>
	public void ForgetLastTap() => lastTapTime = null;

	/// <summary>
	/// Plays waves that spread from a cell. Returns false if other waves have replaced them before the end.
	/// </summary>
	public Task<bool> PlayWavesAsync(Position origin, Position[] cells, int waveCount) =>
		PlayAsync(wave.Start(origin, cells, waveCount));

	/// <summary>
	/// Shows the digits of some cells one after the other. Until then, the cells look empty.
	/// </summary>
	public Task RevealAsync(Position[] cells) => PlayAsync(wave.StartReveal(cells));

	Task<bool> PlayAsync(double duration)
	{
		var number = ++waveNumber;

		// Without waiting for the animation, so that the digits to reveal are never visible.
		waveLayer.Invalidate();

		var completion = new TaskCompletionSource<bool>();
		var animation = new Animation(
			elapsed =>
			{
				wave.Elapsed = elapsed;
				waveLayer.Invalidate();
			},
			0, duration);
		animation.Commit(this, "Waves", length: (uint)duration, finished: (_, _) =>
		{
			// MAUI can't tell if the waves are replaced: it also says that they are cancelled when the player has turned off the animations.
			var isReplaced = number != waveNumber;
			if (!isReplaced)
			{
				wave.Stop();
				waveLayer.Invalidate();
			}
			completion.SetResult(!isReplaced);
		});
		return completion.Task;
	}

	void OnThemeChanged(object? sender, AppThemeChangedEventArgs e) => boardLayer.Invalidate();

	void OnTouchStarted(PointF point)
	{
		(touchedPoint, touchedCell) = (point, PositionAt(point));
		isHeld = false;
		var canBeHeld = CandidateHeld is not null && !IsEditingChain && board.Grid[touchedCell].Candidates.Count > 0;
		if (canBeHeld)
			holdTimer.Start();
	}

	void OnTouchMoved(Position cell)
	{
		if (cell != touchedCell)
			holdTimer.Stop();
	}

	void OnHeld()
	{
		isHeld = true;
		ForgetLastTap();

		var cellSize = (float)Width / SudokuGrid.Size;
		CandidateHeld?.Invoke(this, board.Grid.CandidatesIn([touchedCell])
			.MinBy(candidate => BoardGeometry.BoundsOf(candidate, cellSize).Center.Distance(touchedPoint)));
	}

	void OnTouchEnded(Position cell)
	{
		holdTimer.Stop();
		if (isHeld)
			return;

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
