using Art.Generation;
using Art.History;

namespace Art;

/// <summary>
/// Covers a page while a puzzle is being created, then opens the puzzle.
/// </summary>
public partial class LoadingView : ContentView
{
	CancellationTokenSource cancellation = new();

	public LoadingView() => InitializeComponent();

	/// <summary>
	/// Creates a puzzle and opens it. Returns false if the player has cancelled.
	/// </summary>
	public async Task<bool> StartGame(Difficulty difficulty)
	{
		if (IsVisible)
			return false;

		// The view fades in, so that it goes almost unnoticed when the creation is quick.
		Opacity = 0;
		IsVisible = true;
		_ = this.FadeToAsync(1, 500);
		cancellation = new CancellationTokenSource();

		try
		{
			var values = await Task.Run(() => Generator.Generate(difficulty, cancellation.Token));
			await Navigation.PushAsync(new MainPage(Game.Create(difficulty.Name, values), difficulty));
			return true;
		}
		catch (OperationCanceledException)
		{
			return false;
		}
		finally
		{
			IsVisible = false;
		}
	}

	public void Cancel() => cancellation.Cancel();

	void OnCancelClicked(object? sender, EventArgs e) => Cancel();
}
