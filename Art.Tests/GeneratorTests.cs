using Art.Generation;
using Art.Models;
using Art.Solving;

namespace Art.Tests;

public class GeneratorTests
{
	public static TheoryData<Difficulty> Difficulties => [.. Difficulty.All];

	[Theory]
	[MemberData(nameof(Difficulties))]
	public async Task PuzzleHasUniqueSolutionAndExpectedDigits(Difficulty difficulty)
	{
		var puzzle = await Generator.GenerateAsync(difficulty);

		Assert.NotNull(puzzle);
		Assert.True(BruteForce.HasUniqueSolution(puzzle));
		Assert.Equal(difficulty.GivenDigits, puzzle.Count(digit => digit != '0'));
		if (difficulty.IsSymmetrical)
			Assert.All(puzzle.Zip(puzzle.Reverse()), pair => Assert.Equal(pair.First == '0', pair.Second == '0'));
	}

	[Theory]
	[MemberData(nameof(Difficulties))]
	public async Task PuzzleRequiresTheTechniquesOfItsLevel(Difficulty difficulty)
	{
		var puzzle = await Generator.GenerateAsync(difficulty);

		Assert.NotNull(puzzle);
		Assert.True(CanSolve(puzzle, difficulty.Techniques));
		Assert.True(Solver.Solve(puzzle, difficulty.Techniques).BottleneckCount >= difficulty.MinBottlenecks);
		foreach (var requirement in difficulty.Requirements)
			Assert.False(CanSolve(puzzle, difficulty.Techniques.Except(requirement.Techniques)));
	}

	[Fact]
	public async Task GenerationCanBeCancelled()
	{
		using var cancellation = new CancellationTokenSource(100);
		var impossible = new Difficulty("Impossible", "", 24, Solver.Techniques, new Requirement([], 1));

		Assert.Null(await Generator.GenerateAsync(impossible, cancellation.Token));
	}

	static bool CanSolve(string puzzle, IEnumerable<ITechnique> techniques) =>
		Solver.Solve(puzzle, [.. techniques]).IsComplete;
}
