using Art.Generation;

namespace Art;

public partial class NewGamePage : ContentPage
{
	public NewGamePage() => InitializeComponent();

	async void OnDifficultyClicked(object? sender, EventArgs e)
	{
		if (LoadingView.IsVisible)
			return;

		// The loading view fades in, so that it goes almost unnoticed when the generation is quick.
		LoadingView.Opacity = 0;
		LoadingView.IsVisible = true;
		_ = LoadingView.FadeToAsync(1, 500);

		var difficulty = (Difficulty)((Button)sender!).BindingContext;
		var values = await Task.Run(() => Generator.Generate(difficulty));
		await Navigation.PushAsync(new MainPage(difficulty, values));
		LoadingView.IsVisible = false;
	}
}
