namespace Art.Drawing;

/// <summary>
/// The colors of the app, for the light or the dark mode and the theme of the player. In the XAML files, they are dynamic resources with the same names.
/// </summary>
/// <remarks>
/// On Android, the color of the default theme is also in the colors.xml files.
/// </remarks>
public class Palette
{
	public static Palette Current { get; private set; } = Create(isDark: false);

	public required Color Background { get; init; }

	/// <summary>
	/// The color of the texts and of the given digits.
	/// </summary>
	public required Color Ink { get; init; }
	public required Color SecondaryText { get; init; }

	/// <summary>
	/// The color of the theme, for decorations and for backgrounds that hold a large white text.
	/// </summary>
	public required Color Primary { get; init; }

	/// <summary>
	/// The primary color for texts and lines, even on a highlighted background.
	/// </summary>
	public required Color PrimaryText { get; init; }

	/// <summary>
	/// The primary color for backgrounds that hold a small white text.
	/// </summary>
	public required Color PrimaryDark { get; init; }
	public required Color PrimaryMedium { get; init; }
	public required Color PrimaryLight { get; init; }
	public required Color PrimaryPale { get; init; }

	/// <summary>
	/// The background of the bar behind the clock, on Android.
	/// </summary>
	public required Color StatusBar { get; init; }

	/// <summary>
	/// Covers the candidates of the selected digit. It is translucent, to stand out from any background.
	/// </summary>
	public Color CandidateHighlight => Primary.WithAlpha(0.3f);

	/// <summary>
	/// The chains of the player are orange, to tell them from the hints.
	/// </summary>
	public required Color Note { get; init; }
	public required Color NoteLight { get; init; }
	public required Color NotePale { get; init; }

	public required Color Surface { get; init; }
	public required Color SelectedSurface { get; init; }

	/// <summary>
	/// The background of the buttons that are on a surface.
	/// </summary>
	public required Color RaisedSurface { get; init; }
	public required Color ThickLine { get; init; }
	public required Color ThinLine { get; init; }

	public required Color Error { get; init; }
	public required Color Warning { get; init; }

	/// <summary>
	/// Changes the current colors, and shares them with the XAML files.
	/// </summary>
	public static void Apply(AppTheme theme, ResourceDictionary resources)
	{
		Current = Create(isDark: theme == AppTheme.Dark);
		foreach (var property in typeof(Palette).GetProperties().Where(property => property.PropertyType == typeof(Color)))
			resources[property.Name] = property.GetValue(Current);
	}

	/// <summary>
	/// Calculates the colors for the settings of the player.
	/// </summary>
	static Palette Create(bool isDark)
	{
		Color Pick(string light, string dark) => Color.FromArgb(isDark ? dark : light);

		var theme = Settings.Theme.Color;
		var background = Pick("#FFFFFF", "#121617");
		var primaryLight = background.BlendTo(theme, 0.3f);
		return new Palette
		{
			Background = background,
			Ink = Pick("#000000", "#F1F4F4"),
			SecondaryText = Pick("#444444", "#BCC4C6"),

			Primary = theme.ReadableOn(Colors.White, 3),
			PrimaryText = theme.ReadableOn(primaryLight, 5.4),
			PrimaryDark = theme.ReadableOn(Colors.White, 4.6),
			PrimaryMedium = background.BlendTo(theme, 0.62f),
			PrimaryLight = primaryLight,
			PrimaryPale = background.BlendTo(theme, 0.15f),
			StatusBar = isDark ? primaryLight : theme,

			Note = Pick("#B8651B", "#C87428"),
			NoteLight = Pick("#F7DCBD", "#5A3B1D"),
			NotePale = Pick("#FDF3E7", "#3D2C1A"),

			Surface = Pick("#EFEFEF", "#242B2D"),
			SelectedSurface = Pick("#D3D2D5", "#465156"),
			RaisedSurface = Pick("#FFFFFF", "#364043"),
			ThickLine = Pick("#000000", "#8B979A"),
			ThinLine = Pick("#8E8E8E", "#626F73"),

			Error = Pick("#D32F2F", "#EF5350"),
			Warning = Pick("#E57373", "#B94A4A")
		};
	}
}
