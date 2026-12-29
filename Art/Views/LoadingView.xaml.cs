using Art.Generation;
using Art.History;

namespace Art.Views;

/// <summary>
/// Covers a page while a puzzle is being created.
/// </summary>
public partial class LoadingView : ContentView
{
	CancellationTokenSource cancellation = new();

	public LoadingView() => InitializeComponent();

	/// <summary>
	/// Creates a game, or returns null if the player has cancelled.
	/// Once the game is created, the view stays visible until the page is replaced.
	/// </summary>
	public async Task<Game?> CreateGameAsync(Difficulty difficulty)
	{
		if (IsVisible)
			return null;

		// The view fades in, so that it goes almost unnoticed when the creation is quick.
		Opacity = 0;
		IsVisible = true;
		_ = this.FadeToAsync(1, 500);
		cancellation = new CancellationTokenSource();

		if (await Generator.GenerateAsync(difficulty, cancellation.Token) is string puzzle)
			return Game.Create(difficulty.Name, puzzle);

		IsVisible = false;
		return null;
	}

	public void Cancel() => cancellation.Cancel();

	void OnCancelClicked(object? sender, EventArgs e) => Cancel();
}
