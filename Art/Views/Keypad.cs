using Art.Models;

namespace Art.Views;

/// <summary>
/// The nine digits, on 3 columns and 3 rows, below a row of keys declared by the page.
/// </summary>
public class Keypad : Grid
{
	const int ColumnCount = 3;
	const int RowCount = 4;

	readonly DigitKey[] keys;

	public event EventHandler<int>? DigitTapped;

	/// <summary>
	/// Whether the keys disappear when their digit is complete.
	/// </summary>
	public bool HidesCompleteDigits { get; set; }

	/// <summary>
	/// Whether the digits are small, because they are written as candidates.
	/// </summary>
	public bool ShowsNotes
	{
		get;
		set
		{
			field = value;
			foreach (var key in keys)
				key.ShowAsNote(value);
		}
	}

	public Keypad()
	{
		ColumnSpacing = RowSpacing = 4;
		for (var i = 0; i < ColumnCount; i++)
			ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
		for (var i = 0; i < RowCount; i++)
			RowDefinitions.Add(new RowDefinition(GridLength.Star));

		keys = [.. SudokuGrid.AllDigits.Select(CreateKey)];
	}

	public void Update(SudokuGrid grid, int? selectedDigit)
	{
		foreach (var key in keys)
		{
			key.IsVisible = !HidesCompleteDigits || !grid.IsComplete(key.Digit);
			key.Update(grid.RemainingCount(key.Digit), isSelected: key.Digit == selectedDigit);
		}
	}

	public View KeyOf(int digit) => keys[digit - 1];

	DigitKey CreateKey(int digit)
	{
		var key = new DigitKey(digit);
		key.Tapped += (_, _) => DigitTapped?.Invoke(this, digit);

		var (row, column) = Math.DivRem(digit - 1, ColumnCount);
		this.Add(key, column, row + 1);
		return key;
	}

	protected override Size MeasureOverride(double widthConstraint, double heightConstraint)
	{
		// The text is resized before the keys are measured, otherwise it would be cut off.
		var keyHeight = (heightConstraint - (RowCount - 1) * RowSpacing) / RowCount;
		foreach (var key in keys)
			key.ResizeText(keyHeight);
		return base.MeasureOverride(widthConstraint, heightConstraint);
	}
}
