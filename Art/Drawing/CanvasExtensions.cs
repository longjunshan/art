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
	/// Android counts from the top of the line, which is taller than the font size.
	/// </summary>
	static readonly float BaselineOffset = OperatingSystem.IsAndroid() ? 0.05f : 0;

	/// <summary>
	/// Draws a digit exactly in the center of the bounds.
	/// The alignments of the canvas are not used: the vertical one differs between platforms,
	/// and the horizontal one is slow on Android, which measures the text again each time.
	/// </summary>
	public static void DrawDigit(this ICanvas canvas, int digit, RectF bounds, IFont font, float fontSize, Color color)
	{
		var left = bounds.Center.X - DigitWidth / 2 * fontSize;
		var baseline = bounds.Center.Y + (DigitHeight / 2 - BaselineOffset) * fontSize;
#if WINDOWS
		WindowsDigits.Draw(canvas, digit, left, baseline, font, fontSize, color);
#else
		canvas.Font = font;
		canvas.FontSize = fontSize;
		canvas.FontColor = color;
		canvas.DrawString(digit.ToString(), left, baseline, HorizontalAlignment.Left);
#endif
	}
}
