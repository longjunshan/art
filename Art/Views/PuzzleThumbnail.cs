using Art.Drawing;
using Art.History;
using Art.Models;

namespace Art.Views;

/// <summary>
/// A small picture of a personal puzzle, to recognize it and see the progress of its last game. Each digit is a square.
/// </summary>
public class PuzzleThumbnail : GraphicsView, IDrawable
{
	public PuzzleThumbnail()
	{
		Drawable = this;
		InputTransparent = true;
	}

	protected override void OnBindingContextChanged()
	{
		base.OnBindingContextChanged();
		Invalidate();
	}

	public void Draw(ICanvas canvas, RectF dirtyRect)
	{
		// There is no puzzle before the picture is added to a list, nor after it is removed.
		if (BindingContext is not PersonalPuzzle { LastGame: var game })
			return;

		canvas.FillColor = Palette.Current.Background;
		canvas.FillRoundedRectangle(dirtyRect, 3);

		// The squares take 5 units and are 1 unit apart. The boxes are 2 units further apart, and the margin takes 2 units.
		var unit = dirtyRect.Width / 61;
		float Start(int index) => (2 + index * 6 + index / 3 * 2) * unit;

		for (var index = 0; index < game.Digits.Length; index++)
		{
			if (game.Digits[index] == '0')
				continue;

			var (row, column) = Math.DivRem(index, SudokuGrid.Size);
			canvas.FillColor = game.Puzzle[index] == '0' ? Palette.Current.Primary : Palette.Current.Ink;
			canvas.FillRoundedRectangle(Start(column), Start(row), 5 * unit, 5 * unit, unit);
		}
	}
}
