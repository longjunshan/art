namespace Art;

/// <summary>
/// Draws the last year of games: one column per week, one row per day from Monday to Sunday.
/// </summary>
public class HistoryDrawable : IDrawable
{
	public const int WeekCount = 53;
	public const float HeaderHeight = 20;

	/// <summary>
	/// The colors of the days, from no game to four games or more.
	/// </summary>
	public static Color[] DayColors { get; } =
		[.. new[] { "#EFEFEF", "#CCE7EA", "#93CBD2", "#5AABB5", "#2F7F8A" }.Select(Color.FromArgb)];

	public DateOnly Today { get; set; }

	public DateOnly SelectedDay { get; set; }

	public Dictionary<DateOnly, int> GameCounts { get; set; } = [];

	DateOnly FirstDay => Today.AddDays(-DaysSinceMonday(Today) - (WeekCount - 1) * 7);

	public void Draw(ICanvas canvas, RectF dirtyRect)
	{
		var pitch = dirtyRect.Width / WeekCount;
		var margin = pitch * 0.08f;

		canvas.Font = AppFonts.Regular;
		canvas.FontSize = 12;
		canvas.FontColor = Color.FromArgb("#555555");
		canvas.StrokeColor = Color.FromArgb("#282828");
		canvas.StrokeSize = 2;

		for (var day = FirstDay; day <= Today; day = day.AddDays(1))
		{
			var index = day.DayNumber - FirstDay.DayNumber;
			var x = index / 7 * pitch;
			var y = HeaderHeight + index % 7 * pitch;
			var bounds = new RectF(x + margin, y + margin, pitch - 2 * margin, pitch - 2 * margin);

			canvas.FillColor = DayColors[Math.Min(GameCounts.GetValueOrDefault(day), DayColors.Length - 1)];
			canvas.FillRoundedRectangle(bounds, pitch * 0.2f);
			if (day == SelectedDay)
				canvas.DrawRoundedRectangle(bounds, pitch * 0.2f);

			// There is no room for the name of a month that starts in the last columns.
			if (day.Day == 1 && index / 7 < WeekCount - 2)
				canvas.DrawString(day.ToString("MMM", AppCulture.French), x + margin, 0, pitch * 4, HeaderHeight, HorizontalAlignment.Left, VerticalAlignment.Center);
		}
	}

	/// <summary>
	/// Returns the day at a position, or null if there is none.
	/// </summary>
	public DateOnly? DayAt(Point position, double width)
	{
		var pitch = width / WeekCount;
		var (week, weekday) = ((int)(position.X / pitch), (int)Math.Floor((position.Y - HeaderHeight) / pitch));
		if (week is < 0 or >= WeekCount || weekday is < 0 or > 6)
			return null;

		var day = FirstDay.AddDays(week * 7 + weekday);
		return day <= Today ? day : null;
	}

	static int DaysSinceMonday(DateOnly day) => ((int)day.DayOfWeek + 6) % 7;
}
