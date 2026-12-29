using System.Text.Json;

namespace Art.History;

/// <summary>
/// The games of the player, kept in a file.
/// </summary>
public class GameHistory(string path, TimeProvider timeProvider)
{
	/// <summary>
	/// The properties without a setter are calculated from the others, so they are not saved.
	/// </summary>
	static readonly JsonSerializerOptions JsonOptions = new() { IgnoreReadOnlyProperties = true };

	readonly List<Game> games = ReadFile(path);

	/// <summary>
	/// The games, from the oldest to the most recent.
	/// </summary>
	public IReadOnlyList<Game> Games => games;

	public DateOnly Today => DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);

	/// <summary>
	/// Saves a game on which the player has just made a move.
	/// </summary>
	public void Save(Game game)
	{
		if (!games.Contains(game))
			games.Add(game);
		if (!game.PlayedDays.Contains(Today))
			game.PlayedDays.Add(Today);
		WriteFile();
	}

	/// <summary>
	/// Saves the time and the hints of a game, unless the player has not made any move yet.
	/// </summary>
	public void SaveIfStarted(Game game)
	{
		if (games.Contains(game))
			WriteFile();
	}

	public Game[] PlayedOn(DateOnly day) => [.. games.Where(game => game.PlayedDays.Contains(day))];

	/// <summary>
	/// Returns the first game played with a puzzle, or null if there is none.
	/// It is the only one to compare with an opponent, because the player already knows the puzzle in the next ones.
	/// </summary>
	public Game? FindFirstGame(string puzzle) => games.Find(game => game.Puzzle == puzzle);

	/// <summary>
	/// Returns the last game played with a puzzle, or null if there is none.
	/// </summary>
	public Game? FindLastGame(string puzzle) => games.FindLast(game => game.Puzzle == puzzle);

	/// <summary>
	/// Returns the game to play with a puzzle received in a message. The sender becomes the opponent, unless it is the player.
	/// </summary>
	public Game Receive(SharedPuzzle sharedPuzzle, string playerName)
	{
		var game = FindFirstGame(sharedPuzzle.Puzzle) ?? Game.Create(sharedPuzzle.Name, sharedPuzzle.Puzzle);
		if (sharedPuzzle.Result is PlayerResult result && result.PlayerName != playerName)
		{
			game.Opponent = result;
			SaveIfStarted(game);
		}
		return game;
	}

	/// <summary>
	/// Returns the puzzles entered by the player or by someone who has sent them, from the most recent to the oldest.
	/// </summary>
	public PersonalPuzzle[] GetPersonalPuzzles() =>
		[.. games.Where(game => game.IsPersonal)
			.GroupBy(game => game.Puzzle)
			.Select(puzzleGames => new PersonalPuzzle(puzzleGames.Last(), puzzleGames.First().PlayedDays[0]))
			.Reverse()];

	/// <summary>
	/// Renames a puzzle, in all the games played on it.
	/// </summary>
	public void Rename(string puzzle, string name)
	{
		foreach (var game in games.Where(game => game.Puzzle == puzzle))
			game.Name = name;
		WriteFile();
	}

	public Dictionary<DateOnly, int> CountGamesByDay() =>
		games.SelectMany(game => game.PlayedDays).CountBy(day => day).ToDictionary();

	/// <summary>
	/// Returns the number of consecutive days played. The streak is not lost until the end of today.
	/// </summary>
	public int GetStreak()
	{
		var playedDays = games.SelectMany(game => game.PlayedDays).ToHashSet();
		var lastDay = playedDays.Contains(Today) ? Today : Today.AddDays(-1);
		var streak = 0;
		while (playedDays.Contains(lastDay.AddDays(-streak)))
			streak++;
		return streak;
	}

	static List<Game> ReadFile(string path)
	{
		if (!File.Exists(path))
			return [];

		try
		{
			return JsonSerializer.Deserialize<List<Game>>(File.ReadAllText(path), JsonOptions) ?? [];
		}
		catch (JsonException)
		{
			// A damaged file is set aside, otherwise the app could never start again.
			File.Move(path, path + ".damaged", overwrite: true);
			return [];
		}
	}

	void WriteFile()
	{
		// The file is replaced at the end, so that it stays valid even if the app is closed in the meantime.
		var temporaryPath = path + ".tmp";
		Directory.CreateDirectory(Path.GetDirectoryName(path)!);
		File.WriteAllText(temporaryPath, JsonSerializer.Serialize(games, JsonOptions));
		File.Move(temporaryPath, path, overwrite: true);
	}
}
