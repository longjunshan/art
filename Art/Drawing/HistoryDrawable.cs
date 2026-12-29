using Font = Microsoft.Maui.Graphics.Font;

namespace Art.Drawing;

/// <summary>
/// Draws the last year of games: one column per week, one row per day from Monday to Sunday.
/// </summary>
public class HistoryDrawable : IDrawable
{
	public const int WeekCount = 53;
	public const int DaysPerWeek = 7;
	public const float HeaderHeight = 20;

	/// <summary>
	/// The colors of the days, from no game to four games or more.
	/// </summary>
	public static Color[] DayColors =>
	[
		Palette.Current.Surface,
		Palette.Current.PrimaryLight,
		Palette.Current.PrimaryMedium,
		Palette.Current.Primary,
		Palette.Current.PrimaryText
	];

	public DateOnly Today { get; set; }

	public DateOnly SelectedDay { get; set; }

	public Dictionary<DateOnly, int> GameCounts { get; set; } = [];

	DateOnly FirstDay => Today.AddDays(-DaysSinceMonday(Today) - (WeekCount - 1) * DaysPerWeek);

	public void Draw(ICanvas canvas, RectF dirtyRect)
	{
		var daySize = dirtyRect.Width / WeekCount;
		var margin = daySize * 0.08f;
		var dayColors = DayColors;

		// On Windows, the font file would be read again for every month.
		canvas.Font = OperatingSystem.IsWindows() ? Font.Default : AppFonts.Regular;
		canvas.FontSize = 12;
		canvas.FontColor = Palette.Current.SecondaryText;
		canvas.StrokeColor = Palette.Current.Ink;
		canvas.StrokeSize = 2;

		for (var day = FirstDay; day <= Today; day = day.AddDays(1))
		{
			var (week, weekday) = Math.DivRem(day.DayNumber - FirstDay.DayNumber, DaysPerWeek);
			var bounds = new RectF(week * daySize, HeaderHeight + weekday * daySize, daySize, daySize).Inflate(-margin, -margin);

			canvas.FillColor = dayColors[Math.Min(GameCounts.GetValueOrDefault(day), dayColors.Length - 1)];
			canvas.FillRoundedRectangle(bounds, daySize * 0.2f);
			if (day == SelectedDay)
				canvas.DrawRoundedRectangle(bounds, daySize * 0.2f);

			// There is no room for the name of a month that starts in the last columns.
			if (day.Day == 1 && week < WeekCount - 2)
				canvas.DrawString(day.ToString("MMM", AppCulture.French), bounds.X, 0, daySize * 4, HeaderHeight, HorizontalAlignment.Left, VerticalAlignment.Center);
		}
	}

	/// <summary>
	/// Returns the day at a position, or null if there is none.
	/// </summary>
	public DateOnly? DayAt(Point position, double width)
	{
		var daySize = width / WeekCount;
		var week = (int)Math.Floor(position.X / daySize);
		var weekday = (int)Math.Floor((position.Y - HeaderHeight) / daySize);
		if (week is < 0 or >= WeekCount || weekday is < 0 or >= DaysPerWeek)
			return null;

		var day = FirstDay.AddDays(week * DaysPerWeek + weekday);
		return day <= Today ? day : null;
	}

	static int DaysSinceMonday(DateOnly day) => ((int)day.DayOfWeek + DaysPerWeek - 1) % DaysPerWeek;
}
