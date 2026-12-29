namespace Art.Drawing;

/// <summary>
/// The main color of the app, chosen by the player. The palette calculates its other shades.
/// </summary>
/// <remarks>
/// Red and orange are not in the list, because they stand for the mistakes and the chains of the player.
/// </remarks>
public record ColorTheme(string Name, Color Color)
{
	public static ColorTheme Turquoise { get; } = new("Turquoise", Color.FromArgb("#5AABB5"));

	public static ColorTheme[] All { get; } =
	[
		Turquoise,
		new("Bleu", Color.FromArgb("#007AFF")),
		new("Indigo", Color.FromArgb("#5957D6")),
		new("Violet", Color.FromArgb("#915CD9")),
		new("Rose", Color.FromArgb("#D146A3")),
		new("Vert", Color.FromArgb("#33B866"))
	];
}
