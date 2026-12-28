using Microsoft.Maui.Layouts;

namespace Art.Views;

/// <summary>
/// Arranges a board and its keypad to fill a page. The first view is the board. The others share the place of the keypad.
/// </summary>
public class BoardLayout : Layout
{
	protected override ILayoutManager CreateLayoutManager() => new BoardLayoutManager(this);
}
