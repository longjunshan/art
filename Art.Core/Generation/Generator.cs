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
	/// The number of variations of a puzzle to try, before starting again from another grid.
	/// </summary>
	const int MaxVariations = 200;

	/// <summary>
	/// Creates a puzzle for a level, or returns null if it is cancelled.
	/// All the processor cores look for one, because the hardest levels take a long time.
	/// </summary>
	public static async Task<string?> GenerateAsync(Difficulty difficulty, CancellationToken cancellationToken = default)
	{
		using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		var searches = Enumerable.Range(0, Environment.ProcessorCount).Select(_ => Task.Run(() => Generate(difficulty, cancellation.Token)));
		var puzzle = await await Task.WhenAny(searches);
		cancellation.Cancel();
		return puzzle;
	}

	/// <summary>
	/// Creates random puzzles until one matches the level, or returns null if it is cancelled.
	/// </summary>
	static string? Generate(Difficulty difficulty, CancellationToken cancellationToken)
	{
		var cellGroups = GroupCells(difficulty.IsSymmetrical);
		while (!cancellationToken.IsCancellationRequested)
		{
			var solution = CreateFullGrid();
			var puzzle = EraseDigits(solution, cellGroups, difficulty.GivenDigits);

			// It is hard to erase many digits, so a puzzle that has few of them is used to find others.
			for (var i = 0; i < MaxVariations && !cancellationToken.IsCancellationRequested; i++)
			{
				if (Matches(puzzle, difficulty))
					return puzzle;

				var variation = EraseDigits(RestoreDigits(puzzle, cellGroups, solution), cellGroups, difficulty.GivenDigits);
				if (CountDigits(variation) <= CountDigits(puzzle))
					puzzle = variation;
			}
		}
		return null;
	}

	/// <summary>
	/// Returns the cells to erase together: two by two to keep the given digits symmetrical, or one by one.
	/// </summary>
	static int[][] GroupCells(bool isSymmetrical) =>
		isSymmetrical
			? [.. Enumerable.Range(0, CellCount / 2 + 1).Select(cell => new[] { cell, CellCount - 1 - cell })]
			: [.. Enumerable.Range(0, CellCount).Select(cell => new[] { cell })];

	/// <summary>
	/// Erases digits in a random order, as long as the solution remains unique.
	/// </summary>
	static string EraseDigits(string puzzle, int[][] cellGroups, int givenDigits)
	{
		Random.Shared.Shuffle(cellGroups);
		foreach (var cells in cellGroups)
		{
			var smallerPuzzle = Erase(puzzle, cells);
			if (smallerPuzzle != puzzle && CountDigits(smallerPuzzle) >= givenDigits && BruteForce.HasUniqueSolution(smallerPuzzle))
				puzzle = smallerPuzzle;
		}
		return puzzle;
	}

	/// <summary>
	/// Puts back a few digits, so that others can be erased instead.
	/// </summary>
	static string RestoreDigits(string puzzle, int[][] cellGroups, string solution)
	{
		var emptyGroups = cellGroups.Where(cells => puzzle[cells[0]] == '0').ToArray();
		var digits = puzzle.ToCharArray();
		foreach (var cell in Random.Shared.GetItems(emptyGroups, 3).SelectMany(cells => cells))
			digits[cell] = solution[cell];
		return new string(digits);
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
		if (CountDigits(puzzle) > difficulty.GivenDigits)
			return false;

		var resolution = Solver.Solve(puzzle, difficulty.Techniques);
		return resolution.IsComplete
			&& resolution.BottleneckCount >= difficulty.MinBottlenecks
			&& difficulty.Requirements.All(requirement => requirement.IsMetBy(resolution));
	}
}
