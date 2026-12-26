using System.Text.Json;

namespace Art.History;

/// <summary>
/// The games of the player, kept in a file.
/// </summary>
public class GameHistory
{
	readonly string path;

	/// <summary>
	/// The games, from the oldest to the most recent.
	/// </summary>
	public List<Game> Games { get; } = [];

	public GameHistory(string path)
	{
		this.path = path;
		if (File.Exists(path))
			Games = JsonSerializer.Deserialize<List<Game>>(File.ReadAllText(path))!;
	}

	/// <summary>
	/// Saves a game on which the player has just made a move.
	/// </summary>
	public void Save(Game game, DateOnly today)
	{
		if (!Games.Contains(game))
			Games.Add(game);
		if (!game.PlayedDays.Contains(today))
			game.PlayedDays.Add(today);
		WriteFile();
	}

	/// <summary>
	/// Saves the time and the hints of a game, unless the player has not made any move yet.
	/// </summary>
	public void SaveIfStarted(Game game)
	{
		if (Games.Contains(game))
			WriteFile();
	}

	void WriteFile()
	{
		// The file is replaced at the end, so that it stays valid even if the app is closed in the meantime.
		Directory.CreateDirectory(Path.GetDirectoryName(path)!);
		File.WriteAllText(path + ".tmp", JsonSerializer.Serialize(Games));
		File.Move(path + ".tmp", path, overwrite: true);
	}

	public Game[] PlayedOn(DateOnly day) => Games.Where(game => game.PlayedDays.Contains(day)).ToArray();

	/// <summary>
	/// Returns the number of consecutive days played. The streak is not lost until the end of today.
	/// </summary>
	public int GetStreak(DateOnly today)
	{
		var playedDays = Games.SelectMany(game => game.PlayedDays).ToHashSet();
		var lastDay = playedDays.Contains(today) ? today : today.AddDays(-1);
		var streak = 0;
		while (playedDays.Contains(lastDay.AddDays(-streak)))
			streak++;
		return streak;
	}
}
