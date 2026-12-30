using Art.Drawing;

namespace Art;

/// <summary>
/// The choices of the player, kept on the device.
/// </summary>
static class Settings
{
	const string ThemeKey = "Theme";
	const string CellFirstKey = "IsCellFirst";
	const string PetKey = "Pet";
	const string PlayerNameKey = "PlayerName";

	public static ColorTheme Theme
	{
		get;
		set => Preferences.Default.Set(ThemeKey, (field = value).Name);
	} = ColorTheme.All.FirstOrDefault(theme => theme.Name == Preferences.Default.Get(ThemeKey, "")) ?? ColorTheme.Turquoise;

	/// <summary>
	/// Whether the player chooses a cell, then its digit. Otherwise, they choose a digit, then its cells.
	/// </summary>
	public static bool IsCellFirst
	{
		get;
		set => Preferences.Default.Set(CellFirstKey, field = value);
	} = LoadIsCellFirst();

	/// <summary>
	/// The animal shown to the player, as its position in <see cref="Pet.All"/>.
	/// </summary>
	public static int PetIndex
	{
		get => Preferences.Default.Get(PetKey, 0);
		set => Preferences.Default.Set(PetKey, value);
	}

	/// <summary>
	/// The name that signs the shared puzzles, or an empty string until the player chooses one.
	/// </summary>
	public static string PlayerName
	{
		get => Preferences.Default.Get(PlayerNameKey, "");
		set => Preferences.Default.Set(PlayerNameKey, value);
	}

	/// <summary>
	/// The players who already had games before the choice existed keep the input that they know.
	/// The result is saved at once, because the new players will have games too the next time.
	/// </summary>
	static bool LoadIsCellFirst()
	{
		var isCellFirst = Preferences.Default.Get(CellFirstKey, App.GameHistory.Games.Count == 0);
		Preferences.Default.Set(CellFirstKey, isCellFirst);
		return isCellFirst;
	}
}
