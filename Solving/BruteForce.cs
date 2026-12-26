using System.Numerics;
using Art.Models;

namespace Art.Solving;

/// <summary>
/// Solves puzzles by trying every digit, without any technique.
/// </summary>
public class BruteForce
{
	const int Size = SudokuGrid.Size;

	readonly int[] digits;
	readonly CancellationToken cancellationToken;

	// The digits used in each row, column and box, as bit masks: this has to be fast to generate puzzles.
	readonly int[] rows = new int[Size];
	readonly int[] columns = new int[Size];
	readonly int[] boxes = new int[Size];

	BruteForce(int[] digits, CancellationToken cancellationToken = default)
	{
		(this.digits, this.cancellationToken) = (digits, cancellationToken);
		for (var cell = 0; cell < digits.Length; cell++)
		{
			if (digits[cell] != 0)
				Toggle(cell, 1 << digits[cell]);
		}
	}

	/// <summary>
	/// Returns the 81 digits of the solution, row by row.
	/// </summary>
	public static int[] Solve(string values)
	{
		var digits = values.Select(value => value - '0').ToArray();
		if (new BruteForce(digits).CountSolutions(1) == 0)
			throw new ArgumentException("The puzzle has no solution.", nameof(values));
		return digits;
	}

	/// <summary>
	/// Counts the solutions of a puzzle up to a limit.
	/// </summary>
	public static int CountSolutions(string values, int limit, CancellationToken cancellationToken) =>
		new BruteForce(values.Select(value => value - '0').ToArray(), cancellationToken).CountSolutions(limit);

	public static bool HasUniqueSolution(int[] digits) => new BruteForce([.. digits]).CountSolutions(2) == 1;

	/// <summary>
	/// Counts the solutions up to a limit. Once the limit is reached, the digits are those of the last solution.
	/// </summary>
	int CountSolutions(int limit)
	{
		cancellationToken.ThrowIfCancellationRequested();

		// Continue with the empty cell that has the fewest possible digits.
		var bestCell = -1;
		var bestMask = 0;
		var bestCount = Size + 1;
		for (var cell = 0; cell < digits.Length && bestCount > 1; cell++)
		{
			if (digits[cell] != 0)
				continue;

			var mask = 0b11_1111_1110 & ~(rows[cell / Size] | columns[cell % Size] | boxes[BoxOf(cell)]);
			var count = BitOperations.PopCount((uint)mask);
			if (count < bestCount)
				(bestCell, bestMask, bestCount) = (cell, mask, count);
		}
		if (bestCell < 0)
			return 1;

		var solutions = 0;
		for (var digit = 1; digit <= Size; digit++)
		{
			var bit = 1 << digit;
			if ((bestMask & bit) == 0)
				continue;

			digits[bestCell] = digit;
			Toggle(bestCell, bit);
			solutions += CountSolutions(limit - solutions);
			if (solutions == limit)
				return solutions;
			Toggle(bestCell, bit);
		}
		digits[bestCell] = 0;
		return solutions;
	}

	void Toggle(int cell, int bit)
	{
		rows[cell / Size] ^= bit;
		columns[cell % Size] ^= bit;
		boxes[BoxOf(cell)] ^= bit;
	}

	static int BoxOf(int cell) => cell / Size / 3 * 3 + cell % Size / 3;
}
