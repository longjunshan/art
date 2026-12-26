using Art.Drawing;
using Microsoft.Extensions.Logging;

namespace Art;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", AppFonts.RegularFamily);
				fonts.AddFont("OpenSans-Semibold.ttf", AppFonts.SemiboldFamily);
				fonts.AddFont("OpenSans-Bold.ttf", AppFonts.BoldFamily);
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
