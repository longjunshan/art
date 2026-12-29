namespace Art.Drawing;

static class ColorExtensions
{
	/// <summary>
	/// Mixes two colors. The amount goes from 0 for the first one to 1 for the second one.
	/// </summary>
	public static Color BlendTo(this Color from, Color to, float amount) =>
		new(from.Red + (to.Red - from.Red) * amount, from.Green + (to.Green - from.Green) * amount, from.Blue + (to.Blue - from.Blue) * amount);

	/// <summary>
	/// Makes a color darker or lighter, just enough to reach a contrast with its background.
	/// The accessibility guidelines ask for 4.5, or only 3 for a large text. They advise 7 for people with low vision.
	/// </summary>
	public static Color ReadableOn(this Color color, Color background, double contrast)
	{
		var step = background.GetLuminosity() > 0.5f ? -0.01f : 0.01f;
		while (ContrastBetween(color, background) < contrast)
			color = color.WithLuminosity(color.GetLuminosity() + step);
		return color;
	}

	static double ContrastBetween(Color first, Color second)
	{
		var (firstLight, secondLight) = (RelativeLuminanceOf(first), RelativeLuminanceOf(second));
		return (Math.Max(firstLight, secondLight) + 0.05) / (Math.Min(firstLight, secondLight) + 0.05);
	}

	/// <summary>
	/// The light that the eye perceives, from 0 to 1, as defined by the accessibility guidelines.
	/// </summary>
	static double RelativeLuminanceOf(Color color) =>
		0.2126 * ToLinear(color.Red) + 0.7152 * ToLinear(color.Green) + 0.0722 * ToLinear(color.Blue);

	static double ToLinear(float value) =>
		value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
}
