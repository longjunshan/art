using Art.Generation;
using Art.Models;
using Art.Solving;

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

		Assert.True(CanSolve(values, difficulty.HardestTechnique));
		if (difficulty.HardestTechnique > TechniqueLevel.Singles)
			Assert.False(CanSolve(values, difficulty.HardestTechnique - 1));
	}

	static bool CanSolve(string values, TechniqueLevel hardestTechnique)
	{
		var grid = new SudokuGrid();
		grid.Load(values);
		grid.FillCandidates();
		var techniques = Solver.Techniques.Where(technique => technique.Level <= hardestTechnique).ToArray();
		while (Solver.FindFirstStep(grid, techniques) is var (_, step))
			grid.Apply(step);
		return grid.IsSolved;
	}
}
