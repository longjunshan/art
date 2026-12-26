using System.Globalization;

namespace Art;

public static class AppCulture
{
	/// <summary>
	/// The texts of the app are in French, so the dates must be too, whatever the language of the device.
	/// </summary>
	public static CultureInfo French { get; } = CultureInfo.GetCultureInfo("fr-FR");
}
