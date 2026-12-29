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

	public static IFont Regular { get; } = Create("OpenSans-Regular.ttf", "OpenSans-Regular", 400);

	public static IFont Semibold { get; } = Create("OpenSans-Semibold.ttf", "OpenSans-SemiBold", 600);

	public static IFont Bold { get; } = Create("OpenSans-Bold.ttf", "OpenSans-Bold", 700);

	/// <summary>
	/// Android identifies a font by its file name, Apple platforms by its PostScript name, and Windows by its full path, family and weight.
	/// </summary>
	static IFont Create(string fileName, string postScriptName, int weight)
	{
		if (OperatingSystem.IsWindows())
			return new Font($"{new Uri(Path.Combine(AppContext.BaseDirectory, fileName))}#Open Sans", weight);

		return new Font(OperatingSystem.IsAndroid() ? fileName : postScriptName);
	}
}
