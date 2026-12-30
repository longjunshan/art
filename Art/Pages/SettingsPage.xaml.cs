using Art.Drawing;
using Art.Lessons;
using Art.Models;
using Art.Views;

namespace Art.Pages;

/// <summary>
/// Gathers the choices of the player, with a grid that shows their effect.
/// </summary>
public partial class SettingsPage : ContentPage
{
	const int ThemesPerRow = 3;

	readonly ThemeKey[] themeKeys;
	readonly Button cellFirstButton;
	readonly Button digitFirstButton;
	readonly Button[] petButtons;

	public SettingsPage()
	{
		InitializeComponent();
		themeKeys = [.. ColorTheme.All.Select(CreateThemeKey)];
		cellFirstButton = AddButton(InputButtons, "Case d'abord", () => Settings.IsCellFirst = true);
		digitFirstButton = AddButton(InputButtons, "Chiffre d'abord", () => Settings.IsCellFirst = false);
		petButtons = [.. Pet.All.Select((pet, index) => AddButton(PetButtons, pet.Name, () => Settings.PetIndex = index))];

		var lesson = Lesson.Chains;
		var grid = new SudokuGrid(lesson.Puzzle);
		grid.Restore(lesson.Digits, lesson.Candidates);
		Preview.Show(grid);

		Refresh();
	}

	ThemeKey CreateThemeKey(ColorTheme theme, int index)
	{
		var key = new ThemeKey(theme);
		key.Tapped += (_, _) =>
		{
			Settings.Theme = theme;
			Refresh();
		};
		ThemeKeys.Add(key, index % ThemesPerRow, index / ThemesPerRow);
		return key;
	}

	Button AddButton(Grid buttons, string text, Action choose)
	{
		var button = new Button { Text = text };
		button.Clicked += (_, _) =>
		{
			choose();
			Refresh();
		};
		buttons.Add(button, buttons.Count);
		return button;
	}

	void Refresh()
	{
		((App)Application.Current!).ApplyTheme();
		Preview.SelectedCell = Settings.IsCellFirst ? new Position(4, 4) : null;
		Preview.SelectedDigit = Settings.IsCellFirst ? null : 9;

		foreach (var key in themeKeys)
			key.Update(isSelected: key.Theme == Settings.Theme);
		Update(cellFirstButton, isSelected: Settings.IsCellFirst);
		Update(digitFirstButton, isSelected: !Settings.IsCellFirst);
		InputLabel.Text = Settings.IsCellFirst
			? "Touchez une case, puis un chiffre. Le crayon sert à noter."
			: "Touchez un chiffre, puis une case : une fois pour noter, deux fois pour poser.";
		foreach (var (index, button) in petButtons.Index())
			Update(button, isSelected: index == Settings.PetIndex);
		PlayerNameLabel.Text = Settings.PlayerName == "" ? "Choisir" : Settings.PlayerName;
	}

	static void Update(Button button, bool isSelected) =>
		button.Style = (Style)Application.Current!.Resources[isSelected ? "PanelPrimaryButton" : "PanelSecondaryButton"];

	async void OnPlayerNameTapped(object? sender, TappedEventArgs e)
	{
		await PuzzleSharing.AskPlayerNameAsync(this);
		Refresh();
	}

	async void OnPrivacyClicked(object? sender, EventArgs e) =>
		await Launcher.Default.OpenAsync("https://github.com/longjunshan/art/blob/main/PRIVACY_POLICY.md");
}
