using Art.History;
using Microsoft.Extensions.DependencyInjection;

namespace Art;

public partial class App : Application
{
	/// <summary>
	/// The games of the player.
	/// </summary>
	public static GameHistory GameHistory { get; } = new(Path.Combine(FileSystem.AppDataDirectory, "Art", "games.json"));

	/// <summary>
	/// Whether the player has locked the phone or is using another app.
	/// </summary>
	public static bool IsInBackground { get; private set; }

	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		var window = new Window(new AppShell());
		window.Stopped += (_, _) => IsInBackground = true;
		window.Resumed += (_, _) => IsInBackground = false;
		return window;
	}
}