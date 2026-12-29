using Art.Drawing;
using Microsoft.Maui.Controls.Shapes;

namespace Art.Views;

/// <summary>
/// A color that the player can choose, with its name.
/// </summary>
public class ThemeKey : VerticalStackLayout
{
	readonly Label checkMark;

	public ColorTheme Theme { get; }

	public event EventHandler? Tapped;

	public ThemeKey(ColorTheme theme)
	{
		Theme = theme;
		checkMark = new Label
		{
			Text = "✓",
			FontSize = 22,
			FontFamily = AppFonts.BoldFamily,
			TextColor = Colors.White,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};

		Spacing = 4;
		Padding = new Thickness(0, 8);
		Children.Add(new Border
		{
			BackgroundColor = theme.Color,
			StrokeThickness = 0,
			StrokeShape = new Ellipse(),
			WidthRequest = 44,
			HeightRequest = 44,
			Content = checkMark
		});
		Children.Add(new Label { Text = theme.Name, HorizontalOptions = LayoutOptions.Center });
		SemanticProperties.SetDescription(this, theme.Name);

		var tap = new TapGestureRecognizer();
		tap.Tapped += (_, _) => Tapped?.Invoke(this, EventArgs.Empty);
		GestureRecognizers.Add(tap);
	}

	public void Update(bool isSelected) => checkMark.IsVisible = isSelected;
}
