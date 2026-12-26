namespace Art;

/// <summary>
/// Congratulates the player at the end of a game and offers to start another one.
/// </summary>
public partial class CompletionPanel : ContentView
{
	public event EventHandler? NewGameRequested;

	public event EventHandler? CloseRequested;

	public CompletionPanel() => InitializeComponent();

	public void Open(string difficulty, string playTime, int streak, bool canStartNewGame)
	{
		SummaryLabel.Text = $"{difficulty} : grille terminée en {playTime}" + (streak > 1 ? $"\n{streak} jours d'affilée" : "");
		NewGameButton.IsVisible = canStartNewGame;
		Opacity = 0;
		IsVisible = true;
		_ = this.FadeToAsync(1, 400);
	}

	void OnNewGameClicked(object? sender, EventArgs e) => NewGameRequested?.Invoke(this, e);

	void OnCloseClicked(object? sender, EventArgs e) => CloseRequested?.Invoke(this, e);
}
