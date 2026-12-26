using Font = Microsoft.Maui.Graphics.Font;

namespace Art.Drawing;

/// <summary>
/// The fonts of the theme: their family names for the controls, and font objects for what is drawn on a canvas.
/// </summary>
/// <remarks>
/// Android loads the font file again each time the canvas receives another font object. So these properties must
/// keep the <see cref="IFont"/> type: as <see cref="Font"/> is a struct, it would be a new object for every digit.
/// </remarks>
public static class AppFonts
{
	public const string RegularFamily = "OpenSansRegular";
	public const string SemiboldFamily = "OpenSansSemibold";
	public const string BoldFamily = "OpenSansBold";

	// Android identifies a font by its file name, Apple platforms by its PostScript name.
	public static IFont Regular { get; } = new Font(OperatingSystem.IsAndroid() ? "OpenSans-Regular.ttf" : "OpenSans-Regular");

	public static IFont Semibold { get; } = new Font(OperatingSystem.IsAndroid() ? "OpenSans-Semibold.ttf" : "OpenSans-SemiBold");

	public static IFont Bold { get; } = new Font(OperatingSystem.IsAndroid() ? "OpenSans-Bold.ttf" : "OpenSans-Bold");
}
