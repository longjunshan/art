using Art.Models;
using Art.Solving;

namespace Art.Tests;

public class PuzzleCheckerTests
{
	[Theory]
	[InlineData(Puzzles.Easy)]
	[InlineData(Puzzles.Extreme1)]
	[InlineData("000000010400000000020000000000050407008000300001090000300400200050100000000806000")]
	public void PuzzleWithUniqueSolutionIsAccepted(string puzzle) => Assert.Null(FindProblem(puzzle));

	[Fact]
	public void EmptyGridHasSeveralSolutions() =>
		Assert.Contains("plusieurs solutions", FindProblem(new string('0', 81)));

	[Fact]
	public void MissingDigitsLeadToSeveralSolutions() =>
		Assert.Contains("plusieurs solutions", FindProblem("0000" + Puzzles.Extreme1[4..^8] + "00000000"));

	[Fact]
	public void DuplicateDigitIsReported() =>
		Assert.Contains("en double", FindProblem("55" + Puzzles.Easy[2..]));

	[Fact]
	public void WrongDigitIsReported() =>
		// The right digit of the third cell is 4.
		Assert.Contains("aucune solution", FindProblem("532" + Puzzles.Easy[3..]));

	[Fact]
	public void CompletedGridIsReported() =>
		Assert.Contains("déjà remplie", FindProblem(BruteForce.Solve(Puzzles.Easy)));

	[Fact]
	public void SearchStopsAfterTheTimeout()
	{
		// This puzzle is known to take very long to check.
		const string puzzle = "000005080000601043000000000010500000000106000300000005530000061000000004000000000";

		Assert.Contains("pas pu être vérifiée", PuzzleChecker.FindProblem(puzzle, TimeSpan.FromMilliseconds(100)));
	}

	static string? FindProblem(string puzzle) => PuzzleChecker.FindProblem(puzzle, TimeSpan.FromSeconds(10));
}
