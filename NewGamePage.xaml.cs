using Art.Generation;

namespace Art;

public partial class NewGamePage : ContentPage
{
	public NewGamePage() => InitializeComponent();

	async void OnDifficultyClicked(object? sender, EventArgs e) =>
		await LoadingView.StartGame((Difficulty)((Button)sender!).BindingContext);

	async void OnCustomClicked(object? sender, EventArgs e) => await Navigation.PushAsync(new CustomPage());

	async void OnHistoryClicked(object? sender, EventArgs e) => await Navigation.PushAsync(new HistoryPage());
}
