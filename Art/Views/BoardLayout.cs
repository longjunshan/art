namespace Art.Views;

/// <summary>
/// Arranges a board and its keypad to fill a page.
/// </summary>
static class BoardLayout
{
	const double Spacing = 8;

	public static void Arrange(View container, StackLayout layout, BoardView board, Keypad keypad)
	{
		layout.Spacing = Spacing;
		if (container.Height > container.Width)
		{
			// Portrait: the keypad is below the board, with the same width and at least 60% of its height.
			var boardSize = Math.Max(0, Math.Min(container.Width, (container.Height - Spacing) / 1.6));
			layout.Orientation = StackOrientation.Vertical;
			board.WidthRequest = board.HeightRequest = boardSize;
			keypad.WidthRequest = boardSize;
			keypad.HeightRequest = Math.Clamp(container.Height - boardSize - Spacing, 0, boardSize * 4 / 3);
		}
		else
		{
			// Landscape: the keypad is beside the board and 70% as wide, with square keys.
			var boardSize = Math.Max(0, Math.Min(container.Height, (container.Width - Spacing) / 1.7));
			layout.Orientation = StackOrientation.Horizontal;
			board.WidthRequest = board.HeightRequest = boardSize;
			keypad.WidthRequest = boardSize * 0.7;
			keypad.HeightRequest = keypad.WidthRequest * 4 / 3;
		}
	}
}
