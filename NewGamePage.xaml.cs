using System.Text.Json;
using Art.Models;

namespace Art;

public partial class NewGamePage : ContentPage
{
	Puzzle[] puzzles = [];

	public NewGamePage()
	{
		InitializeComponent();
		LoadPuzzles();
	}

	async void LoadPuzzles()
	{
		using var stream = await FileSystem.OpenAppPackageFileAsync("puzzles.json");
		puzzles = (await JsonSerializer.DeserializeAsync<Puzzle[]>(stream, JsonSerializerOptions.Web))!;

		foreach (var button in DifficultyButtons.OfType<Button>())
			button.IsEnabled = PuzzlesFor(button).Length > 0;
	}

	Puzzle[] PuzzlesFor(Button button) =>
		puzzles.Where(puzzle => puzzle.Difficulty == (string)button.CommandParameter).ToArray();

	async void OnDifficultyClicked(object? sender, EventArgs e)
	{
		var matches = PuzzlesFor((Button)sender!);
		await Navigation.PushAsync(new MainPage(matches[Random.Shared.Next(matches.Length)]));
	}

	void OnIdentifierChanged(object? sender, TextChangedEventArgs e) =>
		LoadButton.IsEnabled = !string.IsNullOrWhiteSpace(e.NewTextValue);

	async void OnLoadClicked(object? sender, EventArgs e)
	{
		await IdentifierEntry.HideSoftInputAsync(CancellationToken.None);
		var puzzle = puzzles.FirstOrDefault(puzzle => puzzle.Id.ToString() == IdentifierEntry.Text?.Trim());
		if (puzzle is null)
			await DisplayAlertAsync("Puzzle introuvable", "Aucun puzzle ne porte cet identifiant.", "OK");
		else
			await Navigation.PushAsync(new MainPage(puzzle));
	}
}
