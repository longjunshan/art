using System.Text.RegularExpressions;

namespace Art.History;

/// <summary>
/// A puzzle received in a message, with the result of the sender if they have completed it.
/// </summary>
/// <remarks>
/// The message ends with a line for the app: the 81 digits, the name of the puzzle and the result, separated by semicolons.
/// The digits are enough, so that a puzzle copied from elsewhere is accepted too.
/// </remarks>
public record SharedPuzzle(string Puzzle, string Name, PlayerResult? Result)
{
	const string DefaultName = "Grille reçue";

	const string Pattern =
		@"(?<![0-9])(?<puzzle>[0-9.]{81})(?![0-9])" +
		@"(;(?<name>[^;\r\n]{1,30})(;(?<player>[^;\r\n]{1,30});(?<score>[0-9]{1,6});(?<seconds>[0-9]{1,7}))?)?";

	public static string CreateMessage(Game game, string playerName)
	{
		var introduction = $"{playerName} propose la grille « {game.Name} ».";
		var code = $"{game.Puzzle};{WithoutSeparator(game.Name)}";
		if (game.Score is int score)
		{
			var hints = game.HintCost == 0 ? ", sans astuce" : "";
			introduction = $"{playerName} a marqué {score} points en {game.PlayTimeText}{hints}, sur la grille « {game.Name} ». Qui fera mieux ?";
			code += $";{WithoutSeparator(playerName)};{score};{(int)game.PlayTime.TotalSeconds}";
		}
		return $"{introduction}\n\nPour jouer : copier ce message en entier, puis toucher « Coller une grille » dans Art.\n\n{code}";
	}

	/// <summary>
	/// Finds the puzzle in a message, or returns null if there is none.
	/// </summary>
	public static SharedPuzzle? Parse(string? message)
	{
		var groups = Regex.Match(message ?? "", Pattern).Groups;
		if (!groups["puzzle"].Success)
			return null;

		var result = groups["score"].Success
			? new PlayerResult(
				groups["player"].Value,
				int.Parse(groups["score"].Value),
				TimeSpan.FromSeconds(int.Parse(groups["seconds"].Value)))
			: null;

		// Other apps often write the empty cells as dots.
		var puzzle = groups["puzzle"].Value.Replace('.', '0');
		return new SharedPuzzle(puzzle, groups["name"].Success ? groups["name"].Value : DefaultName, result);
	}

	static string WithoutSeparator(string name) => name.Replace(';', ',');
}
