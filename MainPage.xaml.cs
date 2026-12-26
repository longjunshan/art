using System.Diagnostics;
using Art.Generation;
using Art.History;
using Art.Models;
using Art.Solving;

namespace Art;

public partial class MainPage : ContentPage
{
	/// <summary>
	/// The longest time between the two taps of a double tap, in milliseconds.
	/// </summary>
	const int DoubleTapDelay = 400;

	readonly Game game;
	readonly Difficulty? difficulty;
	readonly SudokuGrid grid = new();
	readonly DigitKey[] keys = new DigitKey[SudokuGrid.Size];
	readonly SudokuGridDrawable drawable;
	readonly WaveDrawable wave;
	readonly Stopwatch stopwatch = new();
	readonly IDispatcherTimer clockTimer;
	readonly TimeSpan earlierPlayTime;
	readonly Task<int> puzzleValue;
	Score? score;
	Window? window;

	/// <summary>
	/// The time of the last tap on the grid, or 0 if the next one can't be part of a double tap.
	/// </summary>
	long lastTapTime;

	bool hasToggledCandidate;

	/// <param name="game">The game to start or to continue.</param>
	/// <param name="difficulty">The criteria to create another puzzle at the end of the game, if they are known.</param>
	public MainPage(Game game, Difficulty? difficulty)
	{
		InitializeComponent();
		(this.game, this.difficulty) = (game, difficulty);
		Title = TitleLabel.Text = game.Difficulty;
		grid.Load(game.Values);
		grid.Restore(game.Digits, game.Candidates);
		GridView.Drawable = drawable = new SudokuGridDrawable(grid);
		WaveView.Drawable = wave = new WaveDrawable(grid, drawable);
		grid.DigitPlaced += OnDigitPlaced;

		for (var digit = 1; digit <= SudokuGrid.Size; digit++)
			AddKey(digit);

		// Solving the puzzle takes some time, so it is done in advance.
		puzzleValue = Task.Run(() => Score.ValueOf(game.Values));

		earlierPlayTime = game.PlayTime;
		clockTimer = Dispatcher.CreateTimer();
		// Shorter than a second, so that no second is skipped.
		clockTimer.Interval = TimeSpan.FromMilliseconds(200);
		clockTimer.Tick += (_, _) => UpdateClock();
		UpdateClock();

		Refresh();
	}

	void AddKey(int digit)
	{
		var key = new DigitKey(digit);
		key.Tapped += (_, _) =>
		{
			drawable.SelectedDigit = digit;
			lastTapTime = 0;
			Refresh();
		};
		keys[digit - 1] = key;
		Keypad.Add(key, (digit - 1) % 3, (digit - 1) / 3 + 1);
	}

	void OnFillCandidatesTapped(object? sender, TappedEventArgs e)
	{
		grid.FillCandidates();
		Refresh();
	}

	void OnHintTapped(object? sender, TappedEventArgs e) => HintPanel.Open(grid);

	void OnHintChanged(object? sender, EventArgs e)
	{
		Keypad.IsVisible = !HintPanel.IsVisible;
		drawable.Step = HintPanel.CurrentStep;
		Refresh();
	}

	void OnStepRevealed(object? sender, Step step)
	{
		game.HintCost += step.Cost;
		App.GameHistory.SaveIfStarted(game);
	}

	void OnUndoTapped(object? sender, EventArgs e)
	{
		grid.Undo();
		lastTapTime = 0;
		Refresh();
	}

	async void OnUndoHeld(object? sender, EventArgs e)
	{
		var isConfirmed = await DisplayAlertAsync(
			"Recommencer la grille ?",
			"Vos chiffres et vos notes seront effacés. Le temps écoulé et les astuces utilisées restent comptés.",
			"Recommencer", "Annuler");
		if (!isConfirmed)
			return;

		grid.Restart();
		drawable.SelectedCell = null;
		lastTapTime = 0;
		Refresh();
	}

	void OnCellTapped(object? sender, Position cell)
	{
		if (HintPanel.IsVisible)
			return;

		var now = Environment.TickCount64;
		var isDoubleTap = cell == drawable.SelectedCell && now - lastTapTime < DoubleTapDelay;
		lastTapTime = isDoubleTap ? 0 : now;

		drawable.SelectedCell = cell;
		if (isDoubleTap)
			PlaceDigit(cell.Row, cell.Column);
		else
			ToggleCandidate(cell.Row, cell.Column);
		Refresh();
	}

	void ToggleCandidate(int row, int column)
	{
		hasToggledCandidate = drawable.SelectedDigit is not null && grid.Cells[row, column].Value is null;
		if (hasToggledCandidate)
			grid.ToggleCandidate(row, column, drawable.SelectedDigit!.Value);
	}

	void PlaceDigit(int row, int column)
	{
		if (drawable.SelectedDigit is not int digit || grid.Cells[row, column].IsGiven)
			return;

		// The first tap of the double tap has already toggled a candidate: revert it,
		// so that the whole double tap counts as a single change.
		if (hasToggledCandidate)
			grid.Undo();
		grid.ToggleValue(row, column, digit);
	}

	/// <summary>
	/// Rewards the player when a row, a column, a box or the whole grid is complete.
	/// </summary>
	void OnDigitPlaced(Position position)
	{
		var completeUnits = Unit.All.Where(unit => grid.IsSolved || (unit.Cells.Contains(position) && grid.IsComplete(unit)));
		var cells = completeUnits.SelectMany(unit => unit.Cells).Distinct().ToArray();
		if (cells.Length == 0)
			return;

		if (grid.IsSolved)
			PauseClock();

		// A completed game can no longer be changed.
		GridView.InputTransparent = Keypad.InputTransparent = grid.IsSolved;

		var duration = wave.Start(position, cells, waveCount: grid.IsSolved ? 3 : 1);
		var animation = new Animation(
			elapsed =>
			{
				wave.Elapsed = elapsed;
				WaveView.Invalidate();
			},
			0, duration);
		animation.Commit(this, "Wave", length: (uint)duration, finished: (_, isCancelled) =>
		{
			// A cancelled wave has been replaced by another one, which is not finished yet.
			if (isCancelled)
				return;

			wave.Stop();
			WaveView.Invalidate();
			if (grid.IsSolved)
				ShowCompletion();
		});
	}

	void ShowCompletion()
	{
		Keypad.IsVisible = HintPanel.IsVisible = false;
		CompletionPanel.Open(game, score!, App.GameHistory.GetStreak(DateOnly.FromDateTime(DateTime.Now)), canStartNewGame: difficulty is not null);
	}

	async void OnNewGameRequested(object? sender, EventArgs e)
	{
		// The new game replaces this one, so that the back button doesn't return to a completed grid.
		if (await LoadingView.StartGame(difficulty!))
			Navigation.RemovePage(this);
	}

	async void OnCloseRequested(object? sender, EventArgs e) => await Navigation.PopAsync();

	protected override void OnAppearing()
	{
		base.OnAppearing();

		// The clock is also paused when the player locks the phone or uses another app.
		// The page doesn't know its window yet, but the app has only one.
		window = Application.Current!.Windows[0];
		window.Stopped += OnWindowStopped;
		window.Resumed += OnWindowResumed;
		StartClock();
	}

	protected override void OnDisappearing()
	{
		base.OnDisappearing();
		LoadingView.Cancel();

		PauseClock();
		if (window is not null)
		{
			window.Stopped -= OnWindowStopped;
			window.Resumed -= OnWindowResumed;
		}
	}

	void OnWindowStopped(object? sender, EventArgs e) => PauseClock();

	void OnWindowResumed(object? sender, EventArgs e) => StartClock();

	void StartClock()
	{
		// The page can appear in the background, when the puzzle takes a long time to create.
		if (grid.IsSolved || App.IsInBackground)
			return;

		stopwatch.Start();
		clockTimer.Start();
	}

	void PauseClock()
	{
		stopwatch.Stop();
		clockTimer.Stop();
		UpdateClock();
		App.GameHistory.SaveIfStarted(game);
	}

	void UpdateClock()
	{
		game.PlayTime = earlierPlayTime + stopwatch.Elapsed;
		ClockLabel.Text = game.PlayTimeText;
	}

	void Refresh()
	{
		if (drawable.SelectedDigit is int selectedDigit && grid.IsComplete(selectedDigit))
			drawable.SelectedDigit = NextDigitToPlace(selectedDigit);

		for (var digit = 1; digit <= SudokuGrid.Size; digit++)
		{
			keys[digit - 1].IsVisible = !grid.IsComplete(digit);
			keys[digit - 1].Update(grid.RemainingCount(digit), isSelected: digit == drawable.SelectedDigit);
		}

		UndoKey.CanBeHeld = !grid.IsUntouched;
		GridView.Invalidate();
		SaveProgress();
	}

	/// <summary>
	/// Returns the first incomplete digit after the given one, starting again from 1 after 9, or null if there is none.
	/// </summary>
	int? NextDigitToPlace(int digit)
	{
		for (var i = 0; i < SudokuGrid.Size; i++)
		{
			digit = digit % SudokuGrid.Size + 1;
			if (!grid.IsComplete(digit))
				return digit;
		}
		return null;
	}

	void SaveProgress()
	{
		var (digits, candidates) = (grid.Digits, grid.Candidates);
		if (digits == game.Digits && candidates == game.Candidates)
			return;

		(game.Digits, game.Candidates, game.IsCompleted) = (digits, candidates, grid.IsSolved);
		if (game.IsCompleted)
		{
			score = Score.Create(puzzleValue.Result, game.HintCost, game.PlayTime);
			game.Score = score.Total;
		}
		App.GameHistory.Save(game, DateOnly.FromDateTime(DateTime.Now));
	}

	void OnSizeChanged(object? sender, EventArgs e) => BoardLayout.Arrange((View)sender!, GameLayout, GridView, Keypad);
}
