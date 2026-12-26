using Art.Models;

namespace Art.Solving;

/// <summary>
/// Finds the solution of a puzzle by trying every digit, without any technique.
/// </summary>
public static class BruteForce
{
	/// <summary>
	/// Returns the 81 digits of the solution, row by row.
	/// </summary>
	public static int[] Solve(string values)
	{
		var digits = values.Select(value => value - '0').ToArray();
		if (!TrySolve(digits))
			throw new ArgumentException("The puzzle has no solution.", nameof(values));
		return digits;
	}

	static bool TrySolve(int[] digits)
	{
		// Start with the empty cell that has the fewest possible digits.
		var bestCell = -1;
		var bestDigits = new List<int>();
		for (var cell = 0; cell < digits.Length; cell++)
		{
			if (digits[cell] != 0)
				continue;

			var possibleDigits = PossibleDigits(digits, cell);
			if (bestCell < 0 || possibleDigits.Count < bestDigits.Count)
				(bestCell, bestDigits) = (cell, possibleDigits);
		}
		if (bestCell < 0)
			return true;

		foreach (var digit in bestDigits)
		{
			digits[bestCell] = digit;
			if (TrySolve(digits))
				return true;
		}
		digits[bestCell] = 0;
		return false;
	}

	static List<int> PossibleDigits(int[] digits, int cell)
	{
		var (row, column) = (cell / SudokuGrid.Size, cell % SudokuGrid.Size);
		var used = new bool[SudokuGrid.Size + 1];
		for (var i = 0; i < SudokuGrid.Size; i++)
		{
			used[digits[row * SudokuGrid.Size + i]] = true;
			used[digits[i * SudokuGrid.Size + column]] = true;
			used[digits[(row / 3 * 3 + i / 3) * SudokuGrid.Size + column / 3 * 3 + i % 3]] = true;
		}
		return Enumerable.Range(1, SudokuGrid.Size).Where(digit => !used[digit]).ToList();
	}
}
