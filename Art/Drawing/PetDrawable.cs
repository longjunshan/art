namespace Art.Drawing;

/// <summary>
/// Draws a pet, with an outline to stay visible on the light and the dark themes.
/// </summary>
public class PetDrawable : IDrawable
{
	const int ColumnCount = 28;
	const int RowCount = 24;

	/// <summary>
	/// The position of the pet in the drawing, with some space above to jump.
	/// </summary>
	const int Left = 4;
	const int Top = 5;

	/// <summary>
	/// The first column of the tail, for the animals that have a long one.
	/// </summary>
	const int TailColumn = 15;

	const int LeftEyeColumn = 4;
	const int RightEyeColumn = 11;
	const int EyeRow = 7;

	static readonly Color OutlineColor = Color.FromArgb("#4A4440");
	static readonly string[] Paw = ["..X.X..", "X.X.X.X", "X.....X", "..XXX..", ".XXXXX.", ".XX.XX."];

	/// <summary>
	/// The pet to draw, or null to draw only the print of a paw.
	/// </summary>
	public Pet? Pet { get; set; }

	public PetPose Pose { get; set; }

	public void Draw(ICanvas canvas, RectF dirtyRect)
	{
		var pixels = new Color?[RowCount, ColumnCount];
		if (Pet is null)
			AddRows(pixels, Paw, Palette.Current.PrimaryLight, 10, RowCount - Paw.Length - 1);
		else
			AddPet(pixels, Pet);
		DrawPixels(canvas, dirtyRect, pixels);
	}

	void AddPet(Color?[,] pixels, Pet pet)
	{
		var (left, top) = (Left + Pose.Shift, Top - Pose.Height);
		for (var row = 0; row < pet.Rows.Length; row++)
		{
			for (var column = 0; column < pet.Rows[row].Length; column++)
			{
				var tailHeight = Pose.IsTailRaised && column >= TailColumn ? 1 : 0;
				if (pet.Colors.TryGetValue(pet.Rows[row][column], out var color))
					pixels[top + row - tailHeight, left + column] = color;
			}
		}

		foreach (var point in EyeOf(pet))
		{
			var (x, y) = ((int)point.X, top + EyeRow + (int)point.Y);
			pixels[y, left + LeftEyeColumn + x] = pixels[y, left + RightEyeColumn - x] = pet.EyeColor;
		}
		AddOutline(pixels);

		if (Pose.Symbol is PetSymbol symbol)
			AddRows(pixels, symbol.Rows, symbol.Color, ColumnCount - symbol.Rows[0].Length, 2 - Pose.SymbolHeight);
	}

	Point[] EyeOf(Pet pet) => Pose.Eyes switch
	{
		PetEyes.Closed => pet.ClosedEye,
		PetEyes.Happy => pet.HappyEye,
		PetEyes.Worried => [new(0, 0), new(0, 1), new(1, -1)],
		PetEyes.LookingUp => [new(0, -1), new(0, 0)],
		_ => [new(0, 0), new(0, 1)]
	};

	static void AddRows(Color?[,] pixels, string[] rows, Color color, int left, int top)
	{
		for (var row = 0; row < rows.Length; row++)
		{
			for (var column = 0; column < rows[row].Length; column++)
			{
				if (rows[row][column] != '.')
					pixels[top + row, left + column] = color;
			}
		}
	}

	static void AddOutline(Color?[,] pixels)
	{
		var shape = (Color?[,])pixels.Clone();
		for (var row = 0; row < RowCount; row++)
		{
			for (var column = 0; column < ColumnCount; column++)
			{
				var isNearShape = IsFilled(shape, row - 1, column) || IsFilled(shape, row + 1, column)
					|| IsFilled(shape, row, column - 1) || IsFilled(shape, row, column + 1);
				if (isNearShape && !IsFilled(shape, row, column))
					pixels[row, column] = OutlineColor;
			}
		}
	}

	static void DrawPixels(ICanvas canvas, RectF bounds, Color?[,] pixels)
	{
		// Each pixel of the drawing covers a whole number of pixels of the screen, to stay sharp.
		var density = (float)DeviceDisplay.MainDisplayInfo.Density;
		var size = MathF.Floor(bounds.Height * density / RowCount) / density;
		var left = MathF.Floor((bounds.Width - ColumnCount * size) / 2 * density) / density;
		var top = MathF.Floor((bounds.Height - RowCount * size) * density) / density;

		// The pixels overlap a little, otherwise the background would be visible between them.
		var overlap = 1 / density;
		for (var row = 0; row < RowCount; row++)
		{
			for (var column = 0; column < ColumnCount; column++)
			{
				if (pixels[row, column] is not Color color)
					continue;

				canvas.FillColor = color;
				var width = IsFilled(pixels, row, column + 1) ? size + overlap : size;
				var height = IsFilled(pixels, row + 1, column) ? size + overlap : size;
				canvas.FillRectangle(left + column * size, top + row * size, width, height);
			}
		}
	}

	static bool IsFilled(Color?[,] pixels, int row, int column) =>
		row >= 0 && row < RowCount && column >= 0 && column < ColumnCount && pixels[row, column] is not null;
}
