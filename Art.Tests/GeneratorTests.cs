using Art.Generation;
using Art.Models;
using Art.Solving;
using Art.Solving.Techniques;

namespace Art.Tests;

public class GeneratorTests
{
	public static TheoryData<Difficulty> Difficulties => [.. Difficulty.All];

	[Theory]
	[MemberData(nameof(Difficulties))]
	public void PuzzleHasUniqueSolutionAndSymmetricalDigits(Difficulty difficulty)
	{
		var values = Generator.Generate(difficulty);

		Assert.True(BruteForce.HasUniqueSolution(values.Select(value => value - '0').ToArray()));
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

	[Theory]
	[InlineData(22)]
	[InlineData(24)]
	[InlineData(31)]
	[InlineData(36)]
	public void CustomPuzzleHasExactlyTheChosenDigits(int givenDigits)
	{
		var values = Generator.Generate(Difficulty.CreateCustom(givenDigits, Difficulty.CustomTechniques, 1));

		Assert.Equal(givenDigits, values.Count(value => value != '0'));
		Assert.True(BruteForce.HasUniqueSolution(values.Select(value => value - '0').ToArray()));
	}

	[Fact]
	public void CustomPuzzleRequiresTheChosenTechnique()
	{
		var skyscraper = Difficulty.CustomTechniques.Single(technique => technique is Skyscraper);
		var singles = Solver.Techniques.Where(technique => technique.Level == TechniqueLevel.Singles).ToArray();

		var values = Generator.Generate(Difficulty.CreateCustom(30, [skyscraper], 1));

		Assert.True(CanSolve(values, [.. singles, skyscraper]));
		Assert.False(CanSolve(values, singles));
	}

	[Fact]
	public void GenerationCanBeCancelled()
	{
		using var cancellation = new CancellationTokenSource(100);
		var impossible = Difficulty.CreateCustom(24, [], 1);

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
