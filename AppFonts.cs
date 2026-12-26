using Font = Microsoft.Maui.Graphics.Font;

namespace Art;

/// <summary>
/// The fonts of the theme, for what is drawn on a canvas.
/// </summary>
public static class AppFonts
{
	// Android identifies a font by its file name, Apple platforms by its PostScript name.
	public static Font Regular { get; } = new(OperatingSystem.IsAndroid() ? "OpenSans-Regular.ttf" : "OpenSans-Regular");

	public static Font Bold { get; } = new(OperatingSystem.IsAndroid() ? "OpenSans-Semibold.ttf" : "OpenSans-SemiBold");
}
