using Art.Generation;

namespace Art.Pages;

public partial class NewGamePage : ContentPage
{
	public NewGamePage() => InitializeComponent();

	async void OnDifficultyClicked(object? sender, EventArgs e) =>
		await LoadingView.StartGameAsync((Difficulty)((Button)sender!).BindingContext);

	async void OnEnterClicked(object? sender, EventArgs e) => await Navigation.PushAsync(new EntryPage());

	async void OnHistoryClicked(object? sender, EventArgs e) => await Navigation.PushAsync(new HistoryPage());
}
