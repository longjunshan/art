using Art.Generation;
using Art.History;
using Art.Models;
using Art.Solving;
using Art.Views;

namespace Art.Pages;

public partial class GamePage : ContentPage
{
	readonly Difficulty? difficulty;
	readonly GameSession session;
	readonly SudokuGrid grid;
	readonly IDispatcherTimer clockTimer;
	Window? window;
	View? panelBeforePause;
	bool hasToggledCandidate;

	public GamePage(Game game)
	{
		InitializeComponent();
		Title = TitleLabel.Text = game.Name;

		// The pencil is only useful to a player who chooses the cell first.
		if (!Settings.IsCellFirst)
		{
			ActionKeys.Remove(NotesKey);
			ActionKeys.ColumnDefinitions.RemoveAt(3);
		}

		// The puzzles entered by a player have no difficulty.
		difficulty = Difficulty.Find(game.Name);

		session = new GameSession(game, App.GameHistory);
		grid = session.Grid;
		grid.Changed += Refresh;
		grid.DigitPlaced += OnDigitPlaced;
		Board.Show(grid, session.Chain);

		clockTimer = Dispatcher.CreateTimer();
		// Shorter than a second, so that no second is skipped.
		clockTimer.Interval = TimeSpan.FromMilliseconds(200);
		clockTimer.Tick += (_, _) => ShowPlayTime();

		ShowPlayTime();
		Refresh();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();

		// The game is also paused when the player locks the phone or uses another app.
		// The page doesn't know its window yet, but the app has only one.
		window = Application.Current!.Windows[0];
		window.Stopped += OnWindowStopped;
		Pet.Start();

		// The page can appear in the background, when the puzzle takes a long time to create.
		if (App.IsInBackground)
			Pause();
		else
			StartClock();
	}

	protected override void OnDisappearing()
	{
		base.OnDisappearing();
		LoadingView.Cancel();

		StopClock();
		Pet.Stop();
		if (window is not null)
			window.Stopped -= OnWindowStopped;
	}

	void OnWindowStopped(object? sender, EventArgs e) => Pause();

	void OnClockTapped(object? sender, TappedEventArgs e) => Pause();

	/// <summary>
	/// Stops the clock and hides the digits, so that the player can't look for the next ones in the meantime.
	/// </summary>
	void Pause()
	{
		if (grid.IsSolved || PausePanel.IsVisible)
			return;

		StopClock();
		panelBeforePause = new View[] { HintPanel, ChainPanel, Keypad }.First(panel => panel.IsVisible);
		panelBeforePause.IsVisible = PauseIcon.IsVisible = false;
		Board.IsContentHidden = true;
		PausePanel.Open(session.Game.PlayTimeText);
		Pet.Show(PetMood.Asleep);
	}

	void OnResumeRequested(object? sender, EventArgs e)
	{
		PausePanel.IsVisible = Board.IsContentHidden = false;
		panelBeforePause!.IsVisible = PauseIcon.IsVisible = true;
		Pet.Show(Keypad.IsVisible ? PetMood.Calm : PetMood.Thinking);
		StartClock();
	}

	void StartClock()
	{
		if (grid.IsSolved || PausePanel.IsVisible)
			return;

		session.StartClock();
		clockTimer.Start();
	}

	void StopClock()
	{
		clockTimer.Stop();
		session.PauseClock();
		ShowPlayTime();
	}

	void ShowPlayTime()
	{
		session.UpdatePlayTime();
		ClockLabel.Text = session.Game.PlayTimeText;
	}

	void Refresh()
	{
		if (Board.SelectedDigit is int selectedDigit && grid.IsComplete(selectedDigit))
			SelectDigit(NextDigitToPlace(selectedDigit));

		Keypad.Update(grid, Board.SelectedDigit);
		UndoKey.CanBeHeld = !grid.IsUntouched;
	}

	/// <summary>
	/// Returns the first incomplete digit after the given one, starting again from 1 after 9, or null if there is none.
	/// </summary>
	int? NextDigitToPlace(int digit)
	{
		int[] nextDigits = [.. SudokuGrid.AllDigits[digit..], .. SudokuGrid.AllDigits[..digit]];
		return nextDigits.Where(nextDigit => !grid.IsComplete(nextDigit)).Cast<int?>().FirstOrDefault();
	}

	void OnDigitTapped(object? sender, int digit)
	{
		Pet.WakeUp();
		if (Settings.IsCellFirst)
		{
			EnterDigit(digit);
			return;
		}

		SelectDigit(digit);
		Board.ForgetLastTap();
		Refresh();
	}

	/// <summary>
	/// Chooses the digit to use on the grid. The cells around the last one are no longer shaded, as if they were linked to this digit.
	/// </summary>
	void SelectDigit(int? digit)
	{
		Board.SelectedDigit = digit;
		Board.SelectedCell = null;
	}

	/// <summary>
	/// Writes a digit in the selected cell, or erases it if it is already there.
	/// </summary>
	void EnterDigit(int digit)
	{
		if (Board.SelectedCell is not Position cell || grid[cell].IsGiven)
			return;

		if (!NotesKey.IsActive)
			grid.ToggleValue(cell, digit);
		else if (grid[cell].IsEmpty)
			grid.ToggleCandidate(cell, digit);
	}

	void OnNotesTapped(object? sender, EventArgs e) => NotesKey.IsActive = Keypad.ShowsNotes = !NotesKey.IsActive;

	void OnCellTapped(object? sender, CellTap tap)
	{
		if (HintPanel.IsVisible || grid.IsSolved)
			return;

		Pet.WakeUp();
		if (ChainPanel.IsVisible)
		{
			ChainPanel.ContinueTo(tap.Cell);
			return;
		}

		Board.SelectedCell = tap.Cell;
		if (Board.SelectedDigit is not int digit)
			return;

		if (tap.IsDoubleTap)
			PlaceDigit(tap.Cell, digit);
		else
			ToggleCandidate(tap.Cell, digit);
	}

	/// <summary>
	/// Starts a chain, or opens again the one that goes through the cell.
	/// </summary>
	void OnCandidateHeld(object? sender, Candidate candidate)
	{
		if (HintPanel.IsVisible)
			return;

		var chain = session.Chain;
		var cell = candidate.Position;
		var isInChain = chain.IsVisible && chain.Candidates.Any(other => other.Position == cell);
		if (!isInChain)
		{
			// The selected digit comes first, because the candidates are too small to be touched precisely on a phone.
			var isSelectedDigitInCell = Board.SelectedDigit is int digit && grid[cell].Candidates.Contains(digit);
			chain.Start(isSelectedDigitInCell ? new Candidate(cell, Board.SelectedDigit!.Value) : candidate);
		}

		Keypad.IsVisible = false;
		Board.IsEditingChain = true;
		ChainPanel.Open(grid, chain);
		Pet.Show(PetMood.Thinking);
	}

	void OnChainClosed(object? sender, EventArgs e)
	{
		Keypad.IsVisible = true;
		Board.IsEditingChain = false;
		Pet.Show(PetMood.Calm);
	}

	void ToggleCandidate(Position cell, int digit)
	{
		hasToggledCandidate = grid[cell].IsEmpty;
		if (hasToggledCandidate)
			grid.ToggleCandidate(cell, digit);
	}

	void PlaceDigit(Position cell, int digit)
	{
		if (grid[cell].IsGiven)
			return;

		// The first tap of the double tap has already toggled a candidate: revert it,
		// so that the whole double tap counts as a single change.
		if (hasToggledCandidate)
			grid.Undo();
		grid.ToggleValue(cell, digit);
	}

	void OnFillCandidatesTapped(object? sender, TappedEventArgs e) => grid.FillCandidates();

	void OnUndoTapped(object? sender, EventArgs e)
	{
		grid.Undo();
		Board.ForgetLastTap();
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
		session.Chain.Clear();
		Board.SelectedCell = null;
		Board.ForgetLastTap();
	}

	void OnHintTapped(object? sender, TappedEventArgs e) => HintPanel.Open(grid);

	void OnHintChanged(object? sender, EventArgs e)
	{
		Keypad.IsVisible = !HintPanel.IsVisible;
		Board.Hint = HintPanel.CurrentStep;
		Board.ForgetLastTap();
		if (!grid.IsSolved)
			Pet.Show(HintPanel.IsVisible ? PetMood.Thinking : PetMood.Calm);
	}

	void OnStepRevealed(object? sender, Step step) => session.PayForHint(step);

	/// <summary>
	/// Reacts to a digit, after placing the last ones for the player when they are obvious.
	/// </summary>
	async void OnDigitPlaced(Position position)
	{
		var ending = Solver.FindEnding(grid);
		if (ending.Length > 0)
			grid.FillSolution();

		if (grid.IsSolved)
			await CelebrateAsync(position, ending);
		else
			await RewardAsync(position);
	}

	/// <summary>
	/// Rewards the player when a row, a column or a box is complete.
	/// </summary>
	async Task RewardAsync(Position position)
	{
		var completeUnits = Unit.All.Where(unit => unit.Cells.Contains(position) && grid.IsComplete(unit));
		Position[] cells = [.. completeUnits.SelectMany(unit => unit.Cells).Distinct()];

		Pet.Show(grid.HasConflict(position) ? PetMood.Worried : cells.Length > 0 ? PetMood.Proud : PetMood.Hopping);
		if (cells.Length > 0)
			await Board.PlayWavesAsync(position, cells, waveCount: 1);
	}

	/// <summary>
	/// Ends the game: it can no longer be changed.
	/// </summary>
	async Task CelebrateAsync(Position position, Position[] ending)
	{
		Keypad.InputTransparent = true;
		PauseIcon.IsVisible = false;
		StopClock();
		Pet.Show(PetMood.Partying);

		if (ending.Length > 0)
			await Board.RevealAsync(ending);
		if (await Board.PlayWavesAsync(position, Position.All, waveCount: 3))
			ShowCompletion();
	}

	void ShowCompletion()
	{
		Keypad.IsVisible = HintPanel.IsVisible = false;
		CompletionPanel.Open(session.Game, session.Score!, App.GameHistory.GetStreak(), canStartNewGame: difficulty is not null);
	}

	async void OnNewGameRequested(object? sender, EventArgs e)
	{
		if (await LoadingView.CreateGameAsync(difficulty!) is Game game)
			await this.ReplaceWithAsync(new GamePage(game));
	}

	async void OnShareRequested(object? sender, EventArgs e) => await PuzzleSharing.ShareAsync(this, session.Game);

	async void OnCloseRequested(object? sender, EventArgs e) => await this.CloseAsync();
}
