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

	public async Task StartGame(Difficulty difficulty)
	{
		if (IsVisible)
			return;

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
			await Navigation.PushAsync(new MainPage(Game.Create(difficulty.Name, await generation)));
		}
		catch (OperationCanceledException)
		{
			// The player stays on the page.
		}
		IsVisible = false;
	}

	public void Cancel() => cancellation.Cancel();

	void OnCancelClicked(object? sender, EventArgs e) => Cancel();
}
