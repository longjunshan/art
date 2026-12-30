using Art.History;
using Art.Models;
using Art.Solving;
using Art.Views;

namespace Art.Pages;

/// <summary>
/// Lets the player enter the given digits of a puzzle found elsewhere, then play it.
/// </summary>
public partial class EntryPage : ContentPage
{
	const string DraftKey = "EntryDraft";

	readonly SudokuGrid grid = new();

	public EntryPage()
	{
		InitializeComponent();

		// The last grid entered is kept, to finish it later or to fix a mistake noticed while playing.
		grid.Restore(Preferences.Default.Get(DraftKey, grid.Digits), candidates: "");
		grid.Changed += Refresh;
		grid.Changed += SaveDraft;

		Board.Show(grid);
		if (!Settings.IsCellFirst)
			Board.SelectedDigit = 1;
		Refresh();
	}

	void Refresh() => Keypad.Update(grid, Board.SelectedDigit);

	void SaveDraft() => Preferences.Default.Set(DraftKey, grid.Digits);

	void OnDigitTapped(object? sender, int digit)
	{
		if (Settings.IsCellFirst)
		{
			if (Board.SelectedCell is Position cell)
				grid.ToggleValue(cell, digit);
			return;
		}

		Board.SelectedDigit = digit;
		Board.SelectedCell = null;
		Refresh();
	}

	void OnCellTapped(object? sender, CellTap tap)
	{
		Board.SelectedCell = tap.Cell;
		if (Board.SelectedDigit is int digit)
			grid.ToggleValue(tap.Cell, digit);
	}

	void OnClearTapped(object? sender, TappedEventArgs e)
	{
		if (grid.IsUntouched)
			return;

		grid.Restart();
		Board.SelectedCell = null;
	}

	void OnUndoTapped(object? sender, TappedEventArgs e) => grid.Undo();

	async void OnPlayTapped(object? sender, TappedEventArgs e)
	{
		// The last grid entered is still there, and the player may only want to go back to their game.
		var puzzle = grid.Digits;
		if (App.GameHistory.FindLastGame(puzzle) is Game lastGame)
		{
			await this.ReplaceWithAsync(new GamePage(lastGame.ResumeOrRestart()));
			return;
		}

		// The page can't be used during the check.
		EntryLayout.IsEnabled = false;
		var problem = await PuzzleChecker.FindProblemAsync(puzzle);
		EntryLayout.IsEnabled = true;
		if (problem is not null)
		{
			await DisplayAlertAsync("Grille à vérifier", problem, "OK");
			return;
		}

		if (await PuzzleNaming.AskNameAsync(this, "Jouer") is not string name)
			return;

		// The game is saved even before the first move, because the player has spent time entering it.
		var game = Game.Create(name, puzzle);
		App.GameHistory.Save(game);
		await this.ReplaceWithAsync(new GamePage(game));
	}
}
