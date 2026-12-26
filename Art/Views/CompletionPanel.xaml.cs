using Art.History;

namespace Art.Views;

/// <summary>
/// Congratulates the player at the end of a game and offers to start another one.
/// </summary>
public partial class CompletionPanel : ContentView
{
	public event EventHandler? NewGameRequested;

	public event EventHandler? ShareRequested;

	public event EventHandler? CloseRequested;

	public CompletionPanel() => InitializeComponent();

	public void Open(Game game, Score score, int streak, bool canStartNewGame)
	{
		SummaryLabel.Text = $"{game.Name} en {game.PlayTimeText}" + (streak > 1 ? $" · {streak} jours d'affilée" : "");
		DetailLabel.Text = $"Grille {score.PuzzleValue}"
			+ (score.HintCost > 0 ? $" · Astuces −{score.HintCost}" : "")
			+ $" · Vitesse +{score.SpeedBonus}";

		TitleLabel.Text = game.ComparisonText ?? "Bravo !";
		OpponentLabel.Text = game.Opponent?.Text;

		// There is only room for one of them on small phones, and the summary mostly repeats the title of the page.
		OpponentLabel.IsVisible = game.HasOpponent;
		SummaryLabel.IsVisible = !game.HasOpponent;

		// The score counts up from zero.
		new Animation(points => ScoreLabel.Text = $"{(int)points} points", 0, score.Total, Easing.CubicOut)
			.Commit(this, "Score", length: 1200, finished: (_, _) => ScoreLabel.Text = $"{score.Total} points");
		NewGameButton.IsVisible = canStartNewGame;
		Grid.SetColumnSpan(ShareButton, canStartNewGame ? 1 : 2);
		Opacity = 0;
		IsVisible = true;
		_ = this.FadeToAsync(1, 400);
	}

	void OnNewGameClicked(object? sender, EventArgs e) => NewGameRequested?.Invoke(this, e);

	void OnShareClicked(object? sender, EventArgs e) => ShareRequested?.Invoke(this, e);

	void OnCloseClicked(object? sender, EventArgs e) => CloseRequested?.Invoke(this, e);
}
