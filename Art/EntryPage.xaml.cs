using Art.History;
using Art.Models;
using Art.Solving;

namespace Art;

/// <summary>
/// Lets the player enter the given digits of a puzzle found elsewhere, then play it.
/// </summary>
public partial class EntryPage : ContentPage
{
	const string DraftKey = "EntryDraft";
	const string DefaultName = "Grille saisie";

	readonly SudokuGrid grid = new();
	readonly DigitKey[] keys = new DigitKey[SudokuGrid.Size];
	readonly SudokuGridDrawable drawable;

	public EntryPage()
	{
		InitializeComponent();

		// The last grid entered is kept, to finish it later or to fix a mistake noticed while playing.
		grid.Restore(Preferences.Default.Get(DraftKey, new string('0', grid.Cells.Length)), "");
		GridView.Drawable = drawable = new SudokuGridDrawable(grid) { SelectedDigit = 1 };

		for (var i = 0; i < keys.Length; i++)
		{
			var digit = i + 1;
			keys[i] = new DigitKey(digit);
			keys[i].Tapped += (_, _) =>
			{
				drawable.SelectedDigit = digit;
				Refresh();
			};
			Keypad.Add(keys[i], i % 3, i / 3 + 1);
		}
		Refresh();
	}

	void OnCellTapped(object? sender, Position cell)
	{
		drawable.SelectedCell = cell;
		grid.ToggleValue(cell.Row, cell.Column, drawable.SelectedDigit!.Value);
		Refresh();
	}

	void OnClearTapped(object? sender, TappedEventArgs e)
	{
		if (grid.IsUntouched)
			return;

		grid.Restart();
		drawable.SelectedCell = null;
		Refresh();
	}

	void OnUndoTapped(object? sender, TappedEventArgs e)
	{
		grid.Undo();
		Refresh();
	}

	async void OnPlayTapped(object? sender, TappedEventArgs e)
	{
		// The page can't be used during the check, which is nearly always immediate.
		EntryLayout.IsEnabled = false;
		var values = grid.Digits;
		var problem = await Task.Run(() => PuzzleChecker.FindProblem(values, TimeSpan.FromSeconds(5)));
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
		var game = Game.Create(string.IsNullOrWhiteSpace(name) ? DefaultName : name.Trim(), values);
		App.GameHistory.Save(game, DateOnly.FromDateTime(DateTime.Now));
		await Navigation.PushAsync(new MainPage(game, difficulty: null));
		Navigation.RemovePage(this);
	}

	void Refresh()
	{
		for (var digit = 1; digit <= SudokuGrid.Size; digit++)
			keys[digit - 1].Update(grid.RemainingCount(digit), isSelected: digit == drawable.SelectedDigit);

		GridView.Invalidate();
		Preferences.Default.Set(DraftKey, grid.Digits);
	}

	void OnSizeChanged(object? sender, EventArgs e) => BoardLayout.Arrange((View)sender!, EntryLayout, GridView, Keypad);
}
