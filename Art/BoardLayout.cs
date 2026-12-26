namespace Art;

/// <summary>
/// Arranges a grid and its keypad, which has 3 columns and 4 rows, to fill a page.
/// </summary>
static class BoardLayout
{
	public static void Arrange(View container, StackLayout layout, View gridView, Grid keypad)
	{
		if (container.Height > container.Width)
		{
			// Portrait: the keypad is below the grid, with the same width and at least 60% of its height.
			var gridSize = Math.Max(0, Math.Min(container.Width, (container.Height - 8) / 1.6));
			layout.Orientation = StackOrientation.Vertical;
			gridView.WidthRequest = gridView.HeightRequest = gridSize;
			keypad.WidthRequest = gridSize;
			keypad.HeightRequest = Math.Clamp(container.Height - gridSize - 8, 0, gridSize * 4 / 3);
		}
		else
		{
			// Landscape: the keypad is beside the grid and 70% as wide, with square keys.
			var gridSize = Math.Max(0, Math.Min(container.Height, (container.Width - 8) / 1.7));
			layout.Orientation = StackOrientation.Horizontal;
			gridView.WidthRequest = gridView.HeightRequest = gridSize;
			keypad.WidthRequest = gridSize * 0.7;
			keypad.HeightRequest = keypad.WidthRequest * 4 / 3;
		}

		foreach (var key in keypad.Children.OfType<DigitKey>())
			key.ResizeText((keypad.HeightRequest - 3 * keypad.RowSpacing) / 4);
	}
}
