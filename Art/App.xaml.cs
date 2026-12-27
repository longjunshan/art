using Art.Drawing;
using Art.History;

namespace Art;

public partial class App : Application
{
	/// <summary>
	/// The games of the player.
	/// </summary>
	public static GameHistory GameHistory { get; } =
		new(Path.Combine(FileSystem.AppDataDirectory, "Art", "games.json"), TimeProvider.System);

	/// <summary>
	/// Whether the player has locked the phone or is using another app.
	/// </summary>
	public static bool IsInBackground { get; private set; }

	public App()
	{
		InitializeComponent();
		ApplyTheme();
		RequestedThemeChanged += (_, _) => ApplyTheme();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		var window = new Window(new AppShell());
		window.Stopped += (_, _) => IsInBackground = true;
		window.Resumed += (_, _) => IsInBackground = false;
		return window;
	}

	void ApplyTheme() => Palette.Apply(RequestedTheme, Resources);
}