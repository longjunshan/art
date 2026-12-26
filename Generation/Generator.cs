using Art.Models;
using Art.Solving;

namespace Art.Generation;

/// <summary>
/// Creates puzzles for the level chosen by the player.
/// </summary>
public static class Generator
{
	const int CellCount = SudokuGrid.Size * SudokuGrid.Size;

	/// <summary>
	/// Creates random puzzles until one matches the level, and returns its 81 digits row by row, with 0 for the empty cells.
	/// </summary>
	public static string Generate(Difficulty difficulty)
	{
		while (true)
		{
			var values = CreatePuzzle(difficulty.GivenDigits);
			if (Matches(values, difficulty))
				return values;
		}
	}

	/// <summary>
	/// Removes digits from a full grid, as long as the solution remains unique.
	/// They are removed two by two, so that the given digits are symmetrical.
	/// </summary>
	static string CreatePuzzle(int givenDigits)
	{
		var digits = CreateFullGrid();
		var cells = Enumerable.Range(0, CellCount / 2 + 1).ToArray();
		Random.Shared.Shuffle(cells);

		var count = CellCount;
		foreach (var cell in cells)
		{
			var oppositeCell = CellCount - 1 - cell;
			var removedCount = cell == oppositeCell ? 1 : 2;
			if (count - removedCount < givenDigits)
				continue;

			var (digit, oppositeDigit) = (digits[cell], digits[oppositeCell]);
			digits[cell] = digits[oppositeCell] = 0;
			if (BruteForce.HasUniqueSolution(digits))
				count -= removedCount;
			else
				(digits[cell], digits[oppositeCell]) = (digit, oppositeDigit);
		}
		return string.Concat(digits);
	}

	static int[] CreateFullGrid()
	{
		// The three boxes of the diagonal don't affect each other, so they can be filled at random.
		var digits = new int[CellCount];
		foreach (var box in new[] { 0, 4, 8 })
		{
			var boxDigits = Enumerable.Range(1, SudokuGrid.Size).ToArray();
			Random.Shared.Shuffle(boxDigits);
			foreach (var (cell, digit) in Unit.Boxes[box].Cells.Zip(boxDigits))
				digits[cell.Row * SudokuGrid.Size + cell.Column] = digit;
		}
		return BruteForce.Solve(string.Concat(digits));
	}

	/// <summary>
	/// Solves the puzzle like a player, always with the easiest technique, and checks which ones were required.
	/// </summary>
	static bool Matches(string values, Difficulty difficulty)
	{
		var grid = new SudokuGrid();
		grid.Load(values);
		grid.FillCandidates();

		var techniques = Solver.Techniques.Where(technique => technique.Level <= difficulty.HardestTechnique).ToArray();
		var levels = new List<TechniqueLevel>();
		while (!grid.IsSolved)
		{
			if (Solver.FindFirstStep(grid, techniques) is not var (technique, step))
				return false;
			levels.Add(technique.Level);
			grid.Apply(step);
		}

		var advancedSteps = levels.Count(level => level >= TechniqueLevel.Patterns);
		return levels.Count(level => level == difficulty.HardestTechnique) >= difficulty.MinSteps
			&& advancedSteps >= difficulty.MinAdvancedSteps
			&& advancedSteps <= difficulty.MaxAdvancedSteps;
	}
}
