using Microsoft.Maui.Controls.Shapes;

namespace Art;

/// <summary>
/// A key of the keypad, with the number of times that its digit still has to be placed.
/// </summary>
public class DigitKey : Border
{
	readonly Label digitLabel = new()
	{
		TextColor = Color.FromArgb("#5AABB5"),
		FontFamily = "OpenSansSemibold",
		HorizontalOptions = LayoutOptions.Center
	};

	readonly Label remainingLabel = new()
	{
		TextColor = Color.FromArgb("#777777"),
		HorizontalOptions = LayoutOptions.Center
	};

	public event EventHandler? Tapped;

	public DigitKey(int digit)
	{
		digitLabel.Text = digit.ToString();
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
		BackgroundColor = Color.FromArgb(isSelected ? "#D3D2D5" : "#EFEFEF");
	}

	/// <summary>
	/// Adapts the text to the height of the key, for small phones.
	/// </summary>
	public void ResizeText(double keyHeight)
	{
		digitLabel.FontSize = Math.Clamp(keyHeight * 0.48, 1, 28);
		remainingLabel.FontSize = Math.Clamp(keyHeight * 0.24, 1, 13);
	}
}
