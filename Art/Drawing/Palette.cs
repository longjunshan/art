namespace Art.Drawing;

/// <summary>
/// The colors of the app. On Android, the primary color is also in Platforms/Android/Resources/values/colors.xml.
/// </summary>
public static class Palette
{
	public static Color Primary { get; } = Color.FromArgb("#5AABB5");
	public static Color PrimaryDark { get; } = Color.FromArgb("#2F7F8A");
	public static Color PrimaryMedium { get; } = Color.FromArgb("#93CBD2");
	public static Color PrimaryLight { get; } = Color.FromArgb("#CCE7EA");
	public static Color PrimaryPale { get; } = Color.FromArgb("#EEF7F9");

	/// <summary>
	/// Covers the candidates of the selected digit. It is translucent, to stand out from any background.
	/// </summary>
	public static Color CandidateHighlight { get; } = Primary.WithAlpha(0.3f);

	/// <summary>
	/// The chains of the player are orange, to tell them from the hints.
	/// </summary>
	public static Color Note { get; } = Color.FromArgb("#B8651B");
	public static Color NoteLight { get; } = Color.FromArgb("#F7DCBD");
	public static Color NotePale { get; } = Color.FromArgb("#FDF3E7");

	public static Color Surface { get; } = Color.FromArgb("#EFEFEF");
	public static Color SelectedSurface { get; } = Color.FromArgb("#D3D2D5");
	public static Color ThinLine { get; } = Color.FromArgb("#BABABA");

	public static Color Ink { get; } = Colors.Black;
	public static Color SecondaryText { get; } = Color.FromArgb("#555555");
	public static Color MutedText { get; } = Color.FromArgb("#6E6E6E");
	public static Color KeyCaption { get; } = Color.FromArgb("#777777");
	public static Color SectionTitle { get; } = Color.FromArgb("#919191");

	public static Color Error { get; } = Color.FromArgb("#D32F2F");
	public static Color Warning { get; } = Color.FromArgb("#E57373");
}
