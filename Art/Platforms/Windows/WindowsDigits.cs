using System.Numerics;
using Art.Models;
using Microsoft.Graphics.Canvas;
using Microsoft.Graphics.Canvas.Text;
using Microsoft.Maui.Graphics.Win2D;
using Microsoft.Maui.Platform;

namespace Art.Drawing;

/// <summary>
/// Draws the digits on Windows, where the canvas of MAUI would read the font file again for each of them.
/// </summary>
static class WindowsDigits
{
	/// <summary>
	/// The font size of the layouts, which are then scaled.
	/// </summary>
	const float LayoutSize = 100;

	/// <summary>
	/// The distance between the top of a layout and its baseline, for a font size of 1.
	/// </summary>
	const float Ascent = 1.069f;

	/// <summary>
	/// The digits from 1 to 9, for each font.
	/// </summary>
	static readonly Dictionary<IFont, CanvasTextLayout[]> layoutsByFont = [];

	public static void Draw(ICanvas canvas, int digit, float x, float baseline, IFont font, float fontSize, Color color)
	{
		if (!layoutsByFont.TryGetValue(font, out var layouts))
			layoutsByFont[font] = layouts = CreateLayouts(font);

		var session = ((W2DCanvas)canvas).Session;
		var transform = session.Transform;
		session.Transform = Matrix3x2.CreateScale(fontSize / LayoutSize) * Matrix3x2.CreateTranslation(x, baseline - Ascent * fontSize) * transform;
		session.DrawTextLayout(layouts[digit - 1], 0, 0, color.ToWindowsColor());
		session.Transform = transform;
	}

	static CanvasTextLayout[] CreateLayouts(IFont font)
	{
		using var format = new CanvasTextFormat
		{
			FontFamily = font.Name,
			FontSize = LayoutSize,
			FontWeight = new() { Weight = (ushort)font.Weight }
		};
		return [.. SudokuGrid.AllDigits.Select(digit => new CanvasTextLayout(CanvasDevice.GetSharedDevice(), digit.ToString(), format, LayoutSize, LayoutSize))];
	}
}
