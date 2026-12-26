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
	public static string Generate(Difficulty difficulty, CancellationToken cancellationToken = default)
	{
		while (true)
		{
			cancellationToken.ThrowIfCancellationRequested();
			var digits = CreatePuzzle(difficulty.GivenDigits, difficulty.IsSymmetrical);
			if (difficulty.HasExactDigits && digits.Count(digit => digit != 0) != difficulty.GivenDigits)
				continue;

			var values = string.Concat(digits);
			if (Matches(values, difficulty))
				return values;
		}
	}

	/// <summary>
	/// Removes digits from a full grid, as long as the solution remains unique.
	/// To keep them symmetrical, they are removed two by two.
	/// </summary>
	static int[] CreatePuzzle(int givenDigits, bool isSymmetrical)
	{
		var digits = CreateFullGrid();
		var cells = Enumerable.Range(0, isSymmetrical ? CellCount / 2 + 1 : CellCount).ToArray();
		Random.Shared.Shuffle(cells);

		var count = CellCount;
		foreach (var cell in cells)
		{
			var oppositeCell = isSymmetrical ? CellCount - 1 - cell : cell;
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
		return digits;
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

		var usedTechniques = new List<ITechnique>();
		while (!grid.IsSolved)
		{
			if (Solver.FindFirstStep(grid, difficulty.Techniques) is not var (technique, step))
				return false;
			usedTechniques.Add(technique);
			grid.Apply(step);
		}

		return difficulty.Requirements.All(requirement =>
		{
			var steps = usedTechniques.Count(requirement.Techniques.Contains);
			return steps >= requirement.MinSteps && steps <= requirement.MaxSteps;
		});
	}
}
