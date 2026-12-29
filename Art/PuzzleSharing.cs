using Art.History;

namespace Art;

/// <summary>
/// Sends the puzzles of the player by message, signed with their name.
/// </summary>
static class PuzzleSharing
{
	public static async Task ShareAsync(Page page, Game game)
	{
		if (Settings.PlayerName == "")
			await AskPlayerNameAsync(page);
		if (Settings.PlayerName == "")
			return;

		var firstGame = App.GameHistory.FindFirstGame(game.Puzzle) ?? game;
		await Share.Default.RequestAsync(new ShareTextRequest
		{
			Title = "Partager la grille",
			Text = SharedPuzzle.CreateMessage(firstGame, Settings.PlayerName),
			// On iPad and Mac, the menu is a bubble that needs a position.
			PresentationSourceBounds = new Rect(page.Width / 2, page.Height / 2, 0, 0)
		});
	}

	public static async Task AskPlayerNameAsync(Page page)
	{
		var name = await page.DisplayPromptAsync(
			"Votre prénom", "Il signe les grilles que vous partagez.", "OK", "Annuler", maxLength: 20, initialValue: Settings.PlayerName);
		if (!string.IsNullOrWhiteSpace(name))
			Settings.PlayerName = name.Trim();
	}
}
