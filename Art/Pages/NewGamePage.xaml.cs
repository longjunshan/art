using Art.Generation;
using Art.History;

namespace Art.Pages;

public partial class NewGamePage : ContentPage
{
	public NewGamePage() => InitializeComponent();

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

	async void OnEnterClicked(object? sender, EventArgs e) => await this.ReplaceWithAsync(new EntryPage());
}
