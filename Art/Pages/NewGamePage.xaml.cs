using Art.Generation;

namespace Art.Pages;

public partial class NewGamePage : ContentPage
{
	public NewGamePage() => InitializeComponent();

	protected override void OnDisappearing()
	{
		base.OnDisappearing();
		LoadingView.Cancel();
	}

	// The next page replaces this one, so that the back button returns to the home page.

	async void OnDifficultyTapped(object? sender, TappedEventArgs e)
	{
		if (await LoadingView.StartGameAsync((Difficulty)((Border)sender!).BindingContext))
			Navigation.RemovePage(this);
	}

	async void OnEnterClicked(object? sender, EventArgs e)
	{
		await Navigation.PushAsync(new EntryPage());
		Navigation.RemovePage(this);
	}
}
