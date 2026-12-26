using Art.Models;
using Art.Solving;

namespace Art.Generation;

/// <summary>
/// Creates puzzles for the level chosen by the player.
/// </summary>
public static class Generator
{
	const int CellCount = SudokuGrid.CellCount;

	/// <summary>
	/// Creates random puzzles until one matches the level.
	/// </summary>
	public static string Generate(Difficulty difficulty, CancellationToken cancellationToken = default)
	{
		while (true)
		{
			cancellationToken.ThrowIfCancellationRequested();
			var puzzle = CreatePuzzle(difficulty.GivenDigits, difficulty.IsSymmetrical);
			if (Matches(puzzle, difficulty))
				return puzzle;
		}
	}

	/// <summary>
	/// Erases digits from a full grid, as long as the solution remains unique.
	/// To keep them symmetrical, they are erased two by two.
	/// </summary>
	static string CreatePuzzle(int givenDigits, bool isSymmetrical)
	{
		var cellGroups = isSymmetrical
			? Enumerable.Range(0, CellCount / 2 + 1).Select(cell => new[] { cell, CellCount - 1 - cell }).ToArray()
			: Enumerable.Range(0, CellCount).Select(cell => new[] { cell }).ToArray();
		Random.Shared.Shuffle(cellGroups);

		var puzzle = CreateFullGrid();
		foreach (var cells in cellGroups)
		{
			var smallerPuzzle = Erase(puzzle, cells);
			if (CountDigits(smallerPuzzle) >= givenDigits && BruteForce.HasUniqueSolution(smallerPuzzle))
				puzzle = smallerPuzzle;
		}
		return puzzle;
	}

	static string CreateFullGrid()
	{
		// The three boxes of the diagonal don't affect each other, so they can be filled at random.
		var grid = new SudokuGrid();
		foreach (var box in new[] { Unit.Boxes[0], Unit.Boxes[4], Unit.Boxes[8] })
		{
			var digits = SudokuGrid.AllDigits.ToArray();
			Random.Shared.Shuffle(digits);
			foreach (var (cell, digit) in box.Cells.Zip(digits))
				grid[cell].Value = digit;
		}
		return BruteForce.Solve(grid.Digits);
	}

	static string Erase(string puzzle, int[] cells)
	{
		var digits = puzzle.ToCharArray();
		foreach (var cell in cells)
			digits[cell] = '0';
		return new string(digits);
	}

	static int CountDigits(string puzzle) => puzzle.Count(digit => digit != '0');

	static bool Matches(string puzzle, Difficulty difficulty)
	{
		var resolution = Solver.Solve(puzzle, difficulty.Techniques);
		return resolution.IsComplete && difficulty.Requirements.All(requirement => requirement.IsMetBy(resolution));
	}
}
