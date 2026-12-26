using System.Diagnostics;
using Art.Generation;
using Art.History;
using Art.Models;
using Art.Solving;
using Microsoft.Maui.Controls.Shapes;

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
	readonly Border[] keys = new Border[SudokuGrid.Size];
	readonly Label[] digitLabels = new Label[SudokuGrid.Size];
	readonly Label[] remainingLabels = new Label[SudokuGrid.Size];
	readonly SudokuGridDrawable drawable;
	readonly WaveDrawable wave;
	readonly Stopwatch stopwatch = new();
	readonly IDispatcherTimer clockTimer;
	readonly TimeSpan earlierPlayTime;
	readonly Task<int> puzzleValue;
	Score? score;
	Window? window;
	(int Row, int Column) touchedCell;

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
		var digitLabel = new Label
		{
			Text = digit.ToString(),
			TextColor = Color.FromArgb("#5AABB5"),
			FontFamily = "OpenSansSemibold",
			HorizontalOptions = LayoutOptions.Center
		};
		var remainingLabel = new Label
		{
			TextColor = Color.FromArgb("#777777"),
			HorizontalOptions = LayoutOptions.Center
		};
		var key = new Border
		{
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = 6 },
			Content = new VerticalStackLayout
			{
				// The lines are taller than the digits, so they can overlap a little.
				Spacing = -4,
				VerticalOptions = LayoutOptions.Center,
				Children = { digitLabel, remainingLabel }
			}
		};

		var tap = new TapGestureRecognizer();
		tap.Tapped += (_, _) =>
		{
			drawable.SelectedDigit = digit;
			lastTapTime = 0;
			Refresh();
		};
		key.GestureRecognizers.Add(tap);

		keys[digit - 1] = key;
		digitLabels[digit - 1] = digitLabel;
		remainingLabels[digit - 1] = remainingLabel;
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

	void OnUndoTapped(object? sender, TappedEventArgs e)
	{
		grid.Undo();
		lastTapTime = 0;
		Refresh();
	}

	async void OnUndoLongPressed(object? sender, LongPressedEventArgs e)
	{
		if (grid.IsUntouched)
			return;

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

	void OnGridTouchStarted(object? sender, TouchEventArgs e) => touchedCell = CellAt(e.Touches[0]);

	/// <summary>
	/// Handles the taps on the grid. Double taps are not left to the gesture recognizers,
	/// because Android also reports one for two quick taps on neighboring cells.
	/// </summary>
	void OnGridTouchEnded(object? sender, TouchEventArgs e)
	{
		var cell = CellAt(e.Touches[0]);
		if (HintPanel.IsVisible || cell != touchedCell)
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
			// A cancelled wave has been replaced by another one.
			if (!isCancelled)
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

	(int Row, int Column) CellAt(PointF position)
	{
		var cellSize = GridView.Width / SudokuGrid.Size;
		var row = Math.Clamp((int)(position.Y / cellSize), 0, SudokuGrid.Size - 1);
		var column = Math.Clamp((int)(position.X / cellSize), 0, SudokuGrid.Size - 1);
		return (row, column);
	}

	void Refresh()
	{
		if (drawable.SelectedDigit is int selectedDigit && grid.IsComplete(selectedDigit))
			drawable.SelectedDigit = NextDigitToPlace(selectedDigit);

		for (var digit = 1; digit <= SudokuGrid.Size; digit++)
		{
			remainingLabels[digit - 1].Text = grid.RemainingCount(digit).ToString();
			keys[digit - 1].IsVisible = !grid.IsComplete(digit);
			keys[digit - 1].BackgroundColor = Color.FromArgb(digit == drawable.SelectedDigit ? "#D3D2D5" : "#EFEFEF");
		}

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

	void OnSizeChanged(object? sender, EventArgs e)
	{
		var container = (View)sender!;
		if (container.Height > container.Width)
		{
			// Portrait: the keypad is below the grid, with the same width and at least 60% of its height.
			var gridSize = Math.Max(0, Math.Min(container.Width, (container.Height - 8) / 1.6));
			GameLayout.Orientation = StackOrientation.Vertical;
			GridView.WidthRequest = GridView.HeightRequest = gridSize;
			Keypad.WidthRequest = gridSize;
			Keypad.HeightRequest = Math.Clamp(container.Height - gridSize - 8, 0, gridSize * 4 / 3);
		}
		else
		{
			// Landscape: the keypad is beside the grid and 70% as wide, with 3 columns and 4 rows of square keys.
			var gridSize = Math.Max(0, Math.Min(container.Height, (container.Width - 8) / 1.7));
			GameLayout.Orientation = StackOrientation.Horizontal;
			GridView.WidthRequest = GridView.HeightRequest = gridSize;
			Keypad.WidthRequest = gridSize * 0.7;
			Keypad.HeightRequest = Keypad.WidthRequest * 4 / 3;
		}

		// The text shrinks with the keys on small phones.
		var keyHeight = (Keypad.HeightRequest - 3 * Keypad.RowSpacing) / 4;
		foreach (var label in digitLabels)
			label.FontSize = Math.Clamp(keyHeight * 0.48, 1, 28);
		foreach (var label in remainingLabels)
			label.FontSize = Math.Clamp(keyHeight * 0.24, 1, 13);
	}
}
