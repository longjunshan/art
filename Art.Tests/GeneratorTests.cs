using Art.Generation;
using Art.Models;
using Art.Solving;

namespace Art.Tests;

public class GeneratorTests
{
	public static TheoryData<Difficulty> Difficulties => [.. Difficulty.All];

	[Theory]
	[MemberData(nameof(Difficulties))]
	public void PuzzleHasUniqueSolutionAndExpectedDigits(Difficulty difficulty)
	{
		var puzzle = Generator.Generate(difficulty);

		Assert.True(BruteForce.HasUniqueSolution(puzzle));
		Assert.True(puzzle.Count(digit => digit != '0') >= difficulty.GivenDigits);
		if (difficulty.IsSymmetrical)
			Assert.All(puzzle.Zip(puzzle.Reverse()), pair => Assert.Equal(pair.First == '0', pair.Second == '0'));
	}

	[Theory]
	[MemberData(nameof(Difficulties))]
	public void PuzzleRequiresTheTechniquesOfItsLevel(Difficulty difficulty)
	{
		var puzzle = Generator.Generate(difficulty);

		Assert.True(CanSolve(puzzle, difficulty.Techniques));
		foreach (var requirement in difficulty.Requirements)
			Assert.False(CanSolve(puzzle, difficulty.Techniques.Except(requirement.Techniques)));
	}

	[Fact]
	public void GenerationCanBeCancelled()
	{
		using var cancellation = new CancellationTokenSource(100);
		var impossible = new Difficulty("Impossible", 24, Solver.Techniques, new Requirement([], 1));

		Assert.Throws<OperationCanceledException>(() => Generator.Generate(impossible, cancellation.Token));
	}

	static bool CanSolve(string puzzle, IEnumerable<ITechnique> techniques) =>
		Solver.Solve(puzzle, [.. techniques]).IsComplete;
}
