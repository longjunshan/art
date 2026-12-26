using Art.History;

namespace Art;

/// <summary>
/// Congratulates the player at the end of a game and offers to start another one.
/// </summary>
public partial class CompletionPanel : ContentView
{
	public event EventHandler? NewGameRequested;

	public event EventHandler? CloseRequested;

	public CompletionPanel() => InitializeComponent();

	public void Open(Game game, Score score, int streak, bool canStartNewGame)
	{
		SummaryLabel.Text = $"{game.Difficulty} en {game.PlayTimeText}" + (streak > 1 ? $" · {streak} jours d'affilée" : "");
		DetailLabel.Text = $"Grille {score.PuzzleValue}"
			+ (score.HintCost > 0 ? $" · Astuces −{score.HintCost}" : "")
			+ $" · Vitesse +{score.SpeedBonus}";

		// The score counts up from zero.
		new Animation(points => ScoreLabel.Text = $"{(int)points} points", 0, score.Total, Easing.CubicOut)
			.Commit(this, "Score", length: 1200, finished: (_, _) => ScoreLabel.Text = $"{score.Total} points");
		NewGameButton.IsVisible = canStartNewGame;
		Grid.SetColumnSpan(CloseButton, canStartNewGame ? 1 : 2);
		Opacity = 0;
		IsVisible = true;
		_ = this.FadeToAsync(1, 400);
	}

	void OnNewGameClicked(object? sender, EventArgs e) => NewGameRequested?.Invoke(this, e);

	void OnCloseClicked(object? sender, EventArgs e) => CloseRequested?.Invoke(this, e);
}
