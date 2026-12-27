namespace Art.Drawing;

/// <summary>
/// The colors of the app, for the light or the dark theme. In the XAML files, they are dynamic resources with the same names.
/// </summary>
/// <remarks>
/// On Android, the primary color is also in the colors.xml files.
/// </remarks>
public class Palette
{
	static readonly Palette Light = new()
	{
		Background = Colors.White,
		Ink = Colors.Black,
		SecondaryText = Color.FromArgb("#555555"),
		MutedText = Color.FromArgb("#6E6E6E"),
		KeyCaption = Color.FromArgb("#777777"),
		SectionTitle = Color.FromArgb("#919191"),

		Primary = Color.FromArgb("#5AABB5"),
		PrimaryText = Color.FromArgb("#2F7F8A"),
		PrimaryDark = Color.FromArgb("#2F7F8A"),
		PrimaryMedium = Color.FromArgb("#93CBD2"),
		PrimaryLight = Color.FromArgb("#CCE7EA"),
		PrimaryPale = Color.FromArgb("#EEF7F9"),

		Note = Color.FromArgb("#B8651B"),
		NoteLight = Color.FromArgb("#F7DCBD"),
		NotePale = Color.FromArgb("#FDF3E7"),

		Surface = Color.FromArgb("#EFEFEF"),
		SelectedSurface = Color.FromArgb("#D3D2D5"),
		RaisedSurface = Colors.White,
		ThickLine = Colors.Black,
		ThinLine = Color.FromArgb("#BABABA"),

		Error = Color.FromArgb("#D32F2F"),
		Warning = Color.FromArgb("#E57373")
	};

	static readonly Palette Dark = new()
	{
		Background = Color.FromArgb("#121617"),
		Ink = Color.FromArgb("#F1F4F4"),
		SecondaryText = Color.FromArgb("#BCC4C6"),
		MutedText = Color.FromArgb("#98A3A6"),
		KeyCaption = Color.FromArgb("#98A3A6"),
		SectionTitle = Color.FromArgb("#8A9598"),

		Primary = Color.FromArgb("#5AABB5"),
		PrimaryText = Color.FromArgb("#8FD3DC"),
		PrimaryDark = Color.FromArgb("#2F7F8A"),
		PrimaryMedium = Color.FromArgb("#2F7F8A"),
		PrimaryLight = Color.FromArgb("#1F4B51"),
		PrimaryPale = Color.FromArgb("#1A2B2E"),

		Note = Color.FromArgb("#C87428"),
		NoteLight = Color.FromArgb("#5A3B1D"),
		NotePale = Color.FromArgb("#3D2C1A"),

		Surface = Color.FromArgb("#242B2D"),
		SelectedSurface = Color.FromArgb("#465156"),
		RaisedSurface = Color.FromArgb("#364043"),
		ThickLine = Color.FromArgb("#8B979A"),
		ThinLine = Color.FromArgb("#3B4447"),

		Error = Color.FromArgb("#EF5350"),
		Warning = Color.FromArgb("#B94A4A")
	};

	public static Palette Current { get; private set; } = Light;

	public required Color Background { get; init; }

	/// <summary>
	/// The color of the texts and of the given digits.
	/// </summary>
	public required Color Ink { get; init; }
	public required Color SecondaryText { get; init; }
	public required Color MutedText { get; init; }
	public required Color KeyCaption { get; init; }
	public required Color SectionTitle { get; init; }

	public required Color Primary { get; init; }

	/// <summary>
	/// The primary color for texts and lines, even on a highlighted background.
	/// </summary>
	public required Color PrimaryText { get; init; }

	/// <summary>
	/// The primary color for backgrounds that hold a white text.
	/// </summary>
	public required Color PrimaryDark { get; init; }
	public required Color PrimaryMedium { get; init; }
	public required Color PrimaryLight { get; init; }
	public required Color PrimaryPale { get; init; }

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
		Current = theme == AppTheme.Dark ? Dark : Light;
		foreach (var property in typeof(Palette).GetProperties().Where(property => property.PropertyType == typeof(Color)))
			resources[property.Name] = property.GetValue(Current);
	}
}
