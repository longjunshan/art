using Android.App;
using Android.Content.PM;
using Android.Content.Res;
using Android.OS;

namespace Art;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
	/// <summary>
	/// Updates the bar behind the clock. Otherwise, it would keep the color of the previous theme until the app restarts.
	/// </summary>
	public override void OnConfigurationChanged(Configuration newConfig)
	{
		base.OnConfigurationChanged(newConfig);
		FindViewById(Resource.Id.navigationlayout_appbar)?.SetBackgroundColor(new Android.Graphics.Color(GetColor(Resource.Color.colorPrimary)));
	}
}
