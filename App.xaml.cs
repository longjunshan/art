using Art.History;
using Microsoft.Extensions.DependencyInjection;

namespace Art;

public partial class App : Application
{
	/// <summary>
	/// The games of the player.
	/// </summary>
	public static GameHistory GameHistory { get; } = new(Path.Combine(FileSystem.AppDataDirectory, "Art", "games.json"));

	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}