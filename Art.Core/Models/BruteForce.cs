using System.Numerics;

namespace Art.Models;

/// <summary>
/// Solves puzzles by trying every digit, without any technique.
/// </summary>
public class BruteForce
{
	const int Size = SudokuGrid.Size;
	const int AllDigitsMask = 0b11_1111_1110;

	readonly int[] digits;
	readonly CancellationToken cancellationToken;

	// The digits used in each row, column and box, as bit masks: this has to be fast to generate puzzles.
	readonly int[] rows = new int[Size];
	readonly int[] columns = new int[Size];
	readonly int[] boxes = new int[Size];

	BruteForce(string puzzle, CancellationToken cancellationToken = default)
	{
		this.cancellationToken = cancellationToken;
		digits = [.. puzzle.Select(digit => digit - '0')];
		for (var cell = 0; cell < digits.Length; cell++)
		{
			if (digits[cell] != 0)
				Toggle(cell, 1 << digits[cell]);
		}
	}

	public static string Solve(string puzzle)
	{
		var bruteForce = new BruteForce(puzzle);
		if (bruteForce.CountSolutions(limit: 1) == 0)
			throw new ArgumentException("The puzzle has no solution.", nameof(puzzle));
		return string.Concat(bruteForce.digits);
	}

	public static bool HasUniqueSolution(string puzzle) => CountSolutions(puzzle, limit: 2) == 1;

	/// <summary>
	/// Counts the solutions of a puzzle up to a limit.
	/// </summary>
	public static int CountSolutions(string puzzle, int limit, CancellationToken cancellationToken = default) =>
		new BruteForce(puzzle, cancellationToken).CountSolutions(limit);

	/// <summary>
	/// Counts the solutions up to a limit. Once the limit is reached, the digits are those of the last solution.
	/// </summary>
	int CountSolutions(int limit)
	{
		cancellationToken.ThrowIfCancellationRequested();
		if (!TryFindMostConstrainedCell(out var cell, out var possibleDigits))
			return 1;

		var solutions = 0;
		foreach (var digit in SudokuGrid.AllDigits)
		{
			var bit = 1 << digit;
			if ((possibleDigits & bit) == 0)
				continue;

			digits[cell] = digit;
			Toggle(cell, bit);
			solutions += CountSolutions(limit - solutions);
			if (solutions == limit)
				return solutions;
			Toggle(cell, bit);
		}
		digits[cell] = 0;
		return solutions;
	}

	/// <summary>
	/// Finds the empty cell that has the fewest possible digits. Returns false if the grid is full.
	/// </summary>
	bool TryFindMostConstrainedCell(out int bestCell, out int bestMask)
	{
		(bestCell, bestMask) = (-1, 0);
		var bestCount = Size + 1;
		for (var cell = 0; cell < digits.Length && bestCount > 1; cell++)
		{
			if (digits[cell] != 0)
				continue;

			var mask = AllDigitsMask & ~(rows[RowOf(cell)] | columns[ColumnOf(cell)] | boxes[BoxOf(cell)]);
			var count = BitOperations.PopCount((uint)mask);
			if (count < bestCount)
				(bestCell, bestMask, bestCount) = (cell, mask, count);
		}
		return bestCell >= 0;
	}

	void Toggle(int cell, int bit)
	{
		rows[RowOf(cell)] ^= bit;
		columns[ColumnOf(cell)] ^= bit;
		boxes[BoxOf(cell)] ^= bit;
	}

	static int RowOf(int cell) => cell / Size;

	static int ColumnOf(int cell) => cell % Size;

	static int BoxOf(int cell) => RowOf(cell) / 3 * 3 + ColumnOf(cell) / 3;
}
