using Android.App;
using Android.Content.PM;
using Android.Content.Res;
using Android.OS;
using Art.Drawing;
using Microsoft.Maui.Platform;

namespace Art;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
	/// <summary>
	/// Hides the app in the list of recent apps, where the grid could be studied while the game is on pause.
	/// </summary>
	protected override void OnCreate(Bundle? savedInstanceState)
	{
		base.OnCreate(savedInstanceState);
		if (OperatingSystem.IsAndroidVersionAtLeast(33))
			SetRecentsScreenshotEnabled(false);
	}

	protected override void OnResume()
	{
		base.OnResume();
		UpdateStatusBar();
	}

	public override void OnConfigurationChanged(Configuration newConfig)
	{
		base.OnConfigurationChanged(newConfig);
		UpdateStatusBar();
	}

	/// <summary>
	/// Gives the color of the theme to the bar behind the clock, which would otherwise keep the one of the colors.xml files.
	/// </summary>
	public void UpdateStatusBar() =>
		FindViewById(Resource.Id.navigationlayout_appbar)?.SetBackgroundColor(Palette.Current.StatusBar.ToPlatform());
}
