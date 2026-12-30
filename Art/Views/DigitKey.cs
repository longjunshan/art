using Art.Drawing;
using Microsoft.Maui.Controls.Shapes;

namespace Art.Views;

/// <summary>
/// A key of the keypad, with the number of times that its digit still has to be placed.
/// </summary>
public class DigitKey : Border
{
	readonly Label digitLabel;
	readonly Label remainingLabel;

	public int Digit { get; }

	public event EventHandler? Tapped;

	public DigitKey(int digit)
	{
		Digit = digit;
		digitLabel = new Label
		{
			Text = digit.ToString(),
			FontFamily = AppFonts.SemiboldFamily,
			HorizontalOptions = LayoutOptions.Center
		};
		remainingLabel = new Label
		{
			HorizontalOptions = LayoutOptions.Center
		};

		digitLabel.SetDynamicResource(Label.TextColorProperty, nameof(Palette.PrimaryText));
		remainingLabel.SetDynamicResource(Label.TextColorProperty, nameof(Palette.SecondaryText));

		StrokeThickness = 0;
		StrokeShape = new RoundRectangle { CornerRadius = 6 };
		Content = new VerticalStackLayout
		{
			// The lines are taller than the digits, so they can overlap a little.
			Spacing = -4,
			VerticalOptions = LayoutOptions.Center,
			Children = { digitLabel, remainingLabel }
		};

		var tap = new TapGestureRecognizer();
		tap.Tapped += (_, _) => Tapped?.Invoke(this, EventArgs.Empty);
		GestureRecognizers.Add(tap);
	}

	public void Update(int remainingCount, bool isSelected)
	{
		remainingLabel.Text = remainingCount.ToString();
		SetDynamicResource(BackgroundColorProperty, isSelected ? nameof(Palette.SelectedSurface) : nameof(Palette.Surface));
	}

	public void ShowAsNote(bool isNote)
	{
		digitLabel.Scale = isNote ? 0.6 : 1;
		digitLabel.SetDynamicResource(Label.TextColorProperty, isNote ? nameof(Palette.SecondaryText) : nameof(Palette.PrimaryText));
	}

	/// <summary>
	/// Adapts the text to the height of the key, for small phones.
	/// </summary>
	public void ResizeText(double keyHeight)
	{
		digitLabel.FontSize = Math.Clamp(keyHeight * 0.48, 1, 38);
		remainingLabel.FontSize = Math.Clamp(keyHeight * 0.24, 1, 17);
	}
}
