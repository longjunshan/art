namespace Art.Drawing;

/// <summary>
/// An animal in pixel art. Each character of its rows is a color, or a dot where it is transparent.
/// </summary>
/// <param name="Rows">The pixels, from top to bottom.</param>
/// <param name="Colors">The color of each character.</param>
/// <param name="EyeColor">The color of the eyes, which are drawn above the other pixels.</param>
/// <param name="ClosedEye">The left eye when it is closed, relative to its usual position. The right eye is symmetrical.</param>
/// <param name="HappyEye">The left eye when the animal is happy.</param>
public record Pet(string[] Rows, Dictionary<char, Color> Colors, Color EyeColor, Point[] ClosedEye, Point[] HappyEye)
{
	/// <summary>
	/// The animals to choose from. The last choice is to have none.
	/// </summary>
	public static (string Name, Pet? Pet)[] All => [("Renard", Fox), ("Panda", Panda), ("Aucun", null)];

	public static Pet Fox { get; } = new(
		[
			"..D..........D......",
			"..DD........DD......",
			"..DPD......DPD......",
			"..DPOOOOOOOOPD......",
			"..OOOOOOOOOOOO......",
			".OOOOOOOOOOOOOO.....",
			".OOOOOOOOOOOOOO.....",
			".OOOOOOOOOOOOOO..OO.",
			".WWOOOOOOOOOOWW.OOOO",
			".WWWWOOKKOOWWWW.OOOO",
			"..WWWWWKKWWWWW..OOOO",
			"...WWWWWWWWWW...OOOW",
			"....OWWWWWWO...OOOWW",
			"...OOOWWWWOOO..OOOWW",
			"...OOOWWWWOOO.OOOOW.",
			"...OOOOWWOOOOOOOOO..",
			"...OODOOOODOOOOOO...",
			"...KK.KKKK.KK......."
		],
		new()
		{
			['O'] = Color.FromArgb("#E87A2C"),
			['D'] = Color.FromArgb("#B8541B"),
			['W'] = Color.FromArgb("#FFF4E4"),
			['K'] = Color.FromArgb("#33261F"),
			['P'] = Color.FromArgb("#F2A98C")
		},
		EyeColor: Color.FromArgb("#33261F"),
		ClosedEye: [new(-1, 1), new(0, 1), new(1, 1)],
		HappyEye: [new(-1, 1), new(0, 0), new(1, 1)]);

	public static Pet Panda { get; } = new(
		[
			"..KKK......KKK......",
			".KKKKK....KKKKK.....",
			".KKKWWWWWWWWKKK.....",
			"..KWWWWWWWWWWK......",
			"..WWWWWWWWWWWW......",
			".WWWWWWWWWWWWWW.....",
			".WWKKKWWWWKKKWW.....",
			".WKKKKWWWWKKKKW.....",
			".WKKKKWWWWKKKKW.....",
			".WKKKWWKKWWKKKW.....",
			".WPWWWWKKWWWWPW.....",
			"..WWWWWWWWWWWW......",
			"...KKKKKKKKKK.......",
			"..KKKWWWWWWKKK......",
			".KKKWWWWWWWWKKK.....",
			".KK.WWWWWWWW.KK.....",
			"..KKKWWWWWWKKK......",
			"..KKKK....KKKK......"
		],
		new()
		{
			['W'] = Color.FromArgb("#FBFBF7"),
			['K'] = Color.FromArgb("#2E3136"),
			['P'] = Color.FromArgb("#F2A9A9")
		},
		EyeColor: Color.FromArgb("#FBFBF7"),
		ClosedEye: [new(-1, 1), new(0, 1)],
		HappyEye: [new(-1, 1), new(-1, 0), new(0, 0)]);
}
