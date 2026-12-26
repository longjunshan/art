using System.Text.Json;

namespace Art.History;

/// <summary>
/// The games of the player, kept in a file.
/// </summary>
public class GameHistory(string path, TimeProvider timeProvider)
{
	readonly List<Game> games = File.Exists(path)
		? JsonSerializer.Deserialize<List<Game>>(File.ReadAllText(path))!
		: [];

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

	void WriteFile()
	{
		// The file is replaced at the end, so that it stays valid even if the app is closed in the meantime.
		var temporaryPath = path + ".tmp";
		Directory.CreateDirectory(Path.GetDirectoryName(path)!);
		File.WriteAllText(temporaryPath, JsonSerializer.Serialize(games));
		File.Move(temporaryPath, path, overwrite: true);
	}
}
