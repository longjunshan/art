using System.Diagnostics;
using Art.Generation;
using Art.History;
using Art.Models;
using Art.Solving;
using Microsoft.Maui.Controls.Shapes;

namespace Art;

public partial class MainPage : ContentPage
{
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
	Window? window;
	SudokuCell? toggledCell;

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

	void OnUndoTapped(object? sender, TappedEventArgs e)
	{
		grid.Undo();
		Refresh();
	}

	void OnCellTapped(object? sender, TappedEventArgs e)
	{
		if (HintPanel.IsVisible)
			return;

		var (row, column) = SelectCell(e);
		var cell = grid.Cells[row, column];
		toggledCell = null;
		if (drawable.SelectedDigit is int digit && cell.Value is null)
		{
			grid.ToggleCandidate(row, column, digit);
			toggledCell = cell;
		}
		Refresh();
	}

	void OnCellDoubleTapped(object? sender, TappedEventArgs e)
	{
		if (HintPanel.IsVisible)
			return;

		var (row, column) = SelectCell(e);
		var cell = grid.Cells[row, column];
		if (drawable.SelectedDigit is int digit && !cell.IsGiven)
		{
			// The first click of the double-click has already toggled a candidate: revert it,
			// so that the whole double-click counts as a single change.
			if (toggledCell == cell)
				grid.Undo();
			toggledCell = null;
			grid.ToggleValue(row, column, digit);
		}
		Refresh();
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
		CompletionPanel.Open(game.Difficulty, game.PlayTimeText, App.GameHistory.GetStreak(DateOnly.FromDateTime(DateTime.Now)), canStartNewGame: difficulty is not null);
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
		App.GameHistory.SavePlayTime(game);
	}

	void UpdateClock()
	{
		game.PlayTime = earlierPlayTime + stopwatch.Elapsed;
		ClockLabel.Text = game.PlayTimeText;
	}

	(int Row, int Column) SelectCell(TappedEventArgs e)
	{
		var position = e.GetPosition(GridView)!.Value;
		var cellSize = GridView.Width / SudokuGrid.Size;
		var row = Math.Clamp((int)(position.Y / cellSize), 0, SudokuGrid.Size - 1);
		var column = Math.Clamp((int)(position.X / cellSize), 0, SudokuGrid.Size - 1);
		drawable.SelectedCell = (row, column);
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
