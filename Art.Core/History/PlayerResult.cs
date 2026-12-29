namespace Art.History;

/// <summary>
/// The result of a player on a completed puzzle.
/// </summary>
public record PlayerResult(string PlayerName, int Score, TimeSpan PlayTime)
{
	public string Text => $"{PlayerName} : {Score} points en {PlayTime.ToClockText()}";
}
