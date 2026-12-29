namespace Art.Drawing;

static class CanvasExtensions
{
	/// <summary>
	/// The height of the digits in the fonts of the theme, for a font size of 1.
	/// </summary>
	const float DigitHeight = 0.713f;

	/// <summary>
	/// The width of the digits in the fonts of the theme, for a font size of 1. It is the same for all of them.
	/// </summary>
	const float DigitWidth = 0.571f;

	/// <summary>
	/// The distance between the requested baseline and the real one, for a font size of 1.
	/// Android and Windows count from the top of the line, which is taller than the font size.
	/// </summary>
	static readonly float BaselineOffset =
		OperatingSystem.IsAndroid() ? 0.05f
		: OperatingSystem.IsWindows() ? 0.069f
		: 0;

	/// <summary>
	/// Draws a digit exactly in the center of the bounds.
	/// The alignments of the canvas are not used: the vertical one differs between platforms,
	/// and the horizontal one is slow on Android, which measures the text again each time.
	/// </summary>
	public static void DrawDigit(this ICanvas canvas, int digit, RectF bounds, IFont font, float fontSize)
	{
		// On Windows, a text without a size is an error. It happens when the page is being closed.
		if (fontSize <= 0)
			return;

		canvas.Font = font;
		canvas.FontSize = fontSize;
		var baseline = bounds.Center.Y + (DigitHeight / 2 - BaselineOffset) * fontSize;
		canvas.DrawString(digit.ToString(), bounds.Center.X - DigitWidth / 2 * fontSize, baseline, HorizontalAlignment.Left);
	}
}
