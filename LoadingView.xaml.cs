using Art.Generation;
using Art.History;

namespace Art;

/// <summary>
/// Covers a page while a puzzle is being created, then opens the puzzle.
/// </summary>
public partial class LoadingView : ContentView
{
	CancellationTokenSource cancellation = new();

	/// <summary>
	/// What to suggest to the player when the creation takes a long time.
	/// </summary>
	public string Advice { get; set; } = "";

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
		AdviceLabel.Text = "";
		cancellation = new CancellationTokenSource();

		try
		{
			var generation = Task.Run(() => Generator.Generate(difficulty, cancellation.Token));
			if (await Task.WhenAny(generation, Task.Delay(5000)) != generation)
				AdviceLabel.Text = Advice;
			await Navigation.PushAsync(new MainPage(Game.Create(difficulty.Name, await generation), difficulty));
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
