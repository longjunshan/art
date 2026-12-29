using Art.Generation;
using Art.History;

namespace Art.Pages;

public partial class NewGamePage : ContentPage
{
	readonly bool hasPersonalPuzzles = App.GameHistory.GetPersonalPuzzles().Length > 0;

	public NewGamePage()
	{
		InitializeComponent();
		PersonalButton.Text = hasPersonalPuzzles ? "Mes grilles" : "Saisir une grille";
	}

	protected override void OnDisappearing()
	{
		base.OnDisappearing();
		LoadingView.Cancel();
	}

	async void OnDifficultyTapped(object? sender, TappedEventArgs e)
	{
		var difficulty = (Difficulty)((Border)sender!).BindingContext;
		if (await LoadingView.CreateGameAsync(difficulty) is Game game)
			await this.ReplaceWithAsync(new GamePage(game));
	}

	async void OnPersonalClicked(object? sender, EventArgs e) =>
		await this.ReplaceWithAsync(hasPersonalPuzzles ? new PersonalPuzzlesPage() : new EntryPage());
}
