using Art.Generation;

namespace Art;

public partial class NewGamePage : ContentPage
{
	public NewGamePage() => InitializeComponent();

	async void OnDifficultyClicked(object? sender, EventArgs e) =>
		await LoadingView.StartGame((Difficulty)((Button)sender!).BindingContext);

	async void OnEnterClicked(object? sender, EventArgs e) => await Navigation.PushAsync(new EntryPage());

	async void OnHistoryClicked(object? sender, EventArgs e) => await Navigation.PushAsync(new HistoryPage());
}
