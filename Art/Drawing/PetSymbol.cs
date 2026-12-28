namespace Art.Drawing;

/// <summary>
/// A small drawing above a pet, to show what it feels.
/// </summary>
public record PetSymbol(string[] Rows, Color Color)
{
	public static PetSymbol Star { get; } = new(["..X..", ".XXX.", "XXXXX", ".XXX.", ".X.X."], Color.FromArgb("#EF9F27"));

	public static PetSymbol Heart { get; } = new([".X.X.", "XXXXX", "XXXXX", ".XXX.", "..X.."], Color.FromArgb("#E24B6A"));

	public static PetSymbol Exclamation { get; } = new(["..X..", "..X..", "..X..", ".....", "..X.."], Color.FromArgb("#D85A30"));

	public static PetSymbol Question { get; } = new([".XXX.", "X...X", "...X.", ".....", "..X.."], Color.FromArgb("#5AABB5"));

	public static PetSymbol Sleep { get; } = new(["XXXX.", "..X..", ".X...", "XXXX."], Color.FromArgb("#5AABB5"));
}
