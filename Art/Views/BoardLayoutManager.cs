using Microsoft.Maui.Layouts;

namespace Art.Views;

/// <summary>
/// Calculates all the sizes at once, so that resizing a window is smooth.
/// </summary>
class BoardLayoutManager(BoardLayout layout) : ILayoutManager
{
	const double Spacing = 8;

	public Size Measure(double widthConstraint, double heightConstraint)
	{
		var size = new Size(widthConstraint, heightConstraint);
		ForEachVisibleView(new Rect(Point.Zero, size), (view, bounds) => view.Measure(bounds.Width, bounds.Height));
		return size;
	}

	public Size ArrangeChildren(Rect bounds)
	{
		ForEachVisibleView(bounds, (view, viewBounds) => view.Arrange(viewBounds));
		return bounds.Size;
	}

	void ForEachVisibleView(Rect area, Action<IView, Rect> action)
	{
		var (boardBounds, keypadBounds) = Split(area);
		for (var i = 0; i < layout.Count; i++)
		{
			if (layout[i].Visibility != Visibility.Collapsed)
				action(layout[i], i == 0 ? boardBounds : keypadBounds);
		}
	}

	static (Rect Board, Rect Keypad) Split(Rect area)
	{
		if (area.Height > area.Width)
		{
			// Portrait: the keypad is below the board, with the same width and at least 60% of its height.
			var boardSize = Math.Max(0, Math.Min(area.Width, (area.Height - Spacing) / 1.6));
			var keypadHeight = Math.Clamp(area.Height - boardSize - Spacing, 0, boardSize * 4 / 3);
			var left = area.X + (area.Width - boardSize) / 2;
			var top = area.Y + (area.Height - boardSize - Spacing - keypadHeight) / 2;
			return (new Rect(left, top, boardSize, boardSize), new Rect(left, top + boardSize + Spacing, boardSize, keypadHeight));
		}
		else
		{
			// Landscape: the keypad is beside the board, with the same height and at least 60% of its width. The keys are at most square.
			var boardSize = Math.Max(0, Math.Min(area.Height, (area.Width - Spacing) / 1.6));
			var keypadWidth = Math.Clamp(area.Width - boardSize - Spacing, 0, boardSize * 3 / 4);
			var left = area.X + (area.Width - boardSize - Spacing - keypadWidth) / 2;
			var top = area.Y + (area.Height - boardSize) / 2;
			return (new Rect(left, top, boardSize, boardSize), new Rect(left + boardSize + Spacing, top, keypadWidth, boardSize));
		}
	}
}
