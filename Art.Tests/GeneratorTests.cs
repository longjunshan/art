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
		var values = Generator.Generate(difficulty);

		Assert.True(BruteForce.HasUniqueSolution(values.Select(value => value - '0').ToArray()));
		Assert.True(values.Count(value => value != '0') >= difficulty.GivenDigits);
		if (difficulty.IsSymmetrical)
			Assert.All(values.Zip(values.Reverse()), pair => Assert.Equal(pair.First == '0', pair.Second == '0'));
	}

	[Theory]
	[MemberData(nameof(Difficulties))]
	public void PuzzleRequiresTheTechniquesOfItsLevel(Difficulty difficulty)
	{
		var values = Generator.Generate(difficulty);

		Assert.True(CanSolve(values, difficulty.Techniques));
		foreach (var requirement in difficulty.Requirements)
			Assert.False(CanSolve(values, difficulty.Techniques.Except(requirement.Techniques)));
	}

	[Fact]
	public void GenerationCanBeCancelled()
	{
		using var cancellation = new CancellationTokenSource(100);
		var impossible = new Difficulty("Impossible", 24, Solver.Techniques, new Requirement([], 1));

		Assert.Throws<OperationCanceledException>(() => Generator.Generate(impossible, cancellation.Token));
	}

	static bool CanSolve(string values, IEnumerable<ITechnique> techniques)
	{
		var grid = new SudokuGrid();
		grid.Load(values);
		grid.FillCandidates();
		while (Solver.FindFirstStep(grid, techniques) is var (_, step))
			grid.Apply(step);
		return grid.IsSolved;
	}
}
