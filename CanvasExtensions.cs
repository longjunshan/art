using Font = Microsoft.Maui.Graphics.Font;

namespace Art;

static class CanvasExtensions
{
	/// <summary>
	/// The height of the digits in the fonts of the theme, for a font size of 1.
	/// </summary>
	const float DigitHeight = 0.713f;

	/// <summary>
	/// The distance between the requested baseline and the real one, for a font size of 1.
	/// Android counts from the top of the line, which is taller than the font size.
	/// </summary>
	static readonly float BaselineOffset = OperatingSystem.IsAndroid() ? 0.05f : 0;

	/// <summary>
	/// Draws a digit exactly in the center of the bounds.
	/// The vertical alignment of the canvas is not used, because it differs between platforms.
	/// </summary>
	public static void DrawDigit(this ICanvas canvas, int digit, RectF bounds, Font font, float fontSize)
	{
		canvas.Font = font;
		canvas.FontSize = fontSize;
		var baseline = bounds.Center.Y + (DigitHeight / 2 - BaselineOffset) * fontSize;
		canvas.DrawString(digit.ToString(), bounds.Center.X, baseline, HorizontalAlignment.Center);
	}
}
