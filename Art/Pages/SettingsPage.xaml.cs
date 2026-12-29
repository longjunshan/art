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
	readonly Button[] petButtons;

	public SettingsPage()
	{
		InitializeComponent();
		themeKeys = [.. ColorTheme.All.Select(CreateThemeKey)];
		petButtons = [.. Pet.All.Select((pet, index) => CreatePetButton(pet.Name, index))];

		var lesson = Lesson.Chains;
		var grid = new SudokuGrid(lesson.Puzzle);
		grid.Restore(lesson.Digits, lesson.Candidates);
		Preview.Show(grid);
		Preview.SelectedDigit = lesson.Steps[0].Digit;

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

	Button CreatePetButton(string name, int index)
	{
		var button = new Button { Text = name };
		button.Clicked += (_, _) =>
		{
			Settings.PetIndex = index;
			Refresh();
		};
		PetButtons.Add(button, index);
		return button;
	}

	void Refresh()
	{
		((App)Application.Current!).ApplyTheme();
		Preview.Refresh();

		foreach (var key in themeKeys)
			key.Update(isSelected: key.Theme == Settings.Theme);
		foreach (var (index, button) in petButtons.Index())
			button.Style = (Style)Application.Current.Resources[index == Settings.PetIndex ? "PanelPrimaryButton" : "PanelSecondaryButton"];
		PlayerNameLabel.Text = Settings.PlayerName == "" ? "Choisir" : Settings.PlayerName;
	}

	async void OnPlayerNameTapped(object? sender, TappedEventArgs e)
	{
		await PuzzleSharing.AskPlayerNameAsync(this);
		Refresh();
	}

	async void OnPrivacyClicked(object? sender, EventArgs e) =>
		await Launcher.Default.OpenAsync("https://github.com/longjunshan/art/blob/main/PRIVACY_POLICY.md");
}
