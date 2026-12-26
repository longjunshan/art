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
	const string DefaultName = "Grille saisie";

	readonly SudokuGrid grid = new();

	public EntryPage()
	{
		InitializeComponent();

		// The last grid entered is kept, to finish it later or to fix a mistake noticed while playing.
		grid.Restore(Preferences.Default.Get(DraftKey, grid.Digits), candidates: "");
		grid.Changed += Refresh;
		grid.Changed += SaveDraft;

		Board.Show(grid);
		Board.SelectedDigit = 1;
		Refresh();
	}

	void Refresh() => Keypad.Update(grid, Board.SelectedDigit);

	void SaveDraft() => Preferences.Default.Set(DraftKey, grid.Digits);

	void OnDigitTapped(object? sender, int digit)
	{
		Board.SelectedDigit = digit;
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
		// The page can't be used during the check.
		var puzzle = grid.Digits;
		EntryLayout.IsEnabled = false;
		var problem = await PuzzleChecker.FindProblemAsync(puzzle);
		EntryLayout.IsEnabled = true;
		if (problem is not null)
		{
			await DisplayAlertAsync("Grille à vérifier", problem, "OK");
			return;
		}

		var name = await DisplayPromptAsync(
			"Nom de la grille", "Il permet de la retrouver dans l'historique.", "Jouer", "Annuler", DefaultName, maxLength: 30);
		if (name is null)
			return;

		// The game is saved even before the first move, because the player has spent time entering it.
		var game = Game.Create(string.IsNullOrWhiteSpace(name) ? DefaultName : name.Trim(), puzzle);
		App.GameHistory.Save(game);
		await Navigation.PushAsync(new GamePage(game));
		Navigation.RemovePage(this);
	}

	void OnSizeChanged(object? sender, EventArgs e) => BoardLayout.Arrange((View)sender!, EntryLayout, Board, Keypad);
}
