using Art.Drawing;

namespace Art;

/// <summary>
/// The choices of the player, kept on the device.
/// </summary>
static class Settings
{
	const string ThemeKey = "Theme";
	const string PetKey = "Pet";
	const string PlayerNameKey = "PlayerName";

	public static ColorTheme Theme
	{
		get;
		set => Preferences.Default.Set(ThemeKey, (field = value).Name);
	} = ColorTheme.All.FirstOrDefault(theme => theme.Name == Preferences.Default.Get(ThemeKey, "")) ?? ColorTheme.Turquoise;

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
}
