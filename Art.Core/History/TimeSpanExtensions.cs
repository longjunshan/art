namespace Art.History;

static class TimeSpanExtensions
{
	/// <summary>
	/// Returns a play time as shown to the player: "12:34" or "1:02:03".
	/// </summary>
	public static string ToClockText(this TimeSpan playTime) =>
		playTime.TotalHours < 1 ? $"{playTime:mm\\:ss}" : $"{(int)playTime.TotalHours}:{playTime:mm\\:ss}";
}
