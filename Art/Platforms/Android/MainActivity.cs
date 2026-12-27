using Android.App;
using Android.Content.PM;
using Android.Content.Res;
using Android.OS;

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

	/// <summary>
	/// Updates the bar behind the clock. Otherwise, it would keep the color of the previous theme until the app restarts.
	/// </summary>
	public override void OnConfigurationChanged(Configuration newConfig)
	{
		base.OnConfigurationChanged(newConfig);
		FindViewById(Resource.Id.navigationlayout_appbar)?.SetBackgroundColor(new Android.Graphics.Color(GetColor(Resource.Color.colorPrimary)));
	}
}
