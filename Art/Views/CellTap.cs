using Art.Models;

namespace Art.Views;

/// <summary>
/// A tap on a cell. A double tap is reported twice: as a simple tap, then as a double tap.
/// </summary>
public readonly record struct CellTap(Position Cell, bool IsDoubleTap);
