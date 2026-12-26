using Art.Models;
using Art.Solving;

namespace Art.Tests;

public class SolverTests
{
	[Fact]
	public void BruteForceFindsTheSolution()
	{
		var solution = string.Concat(BruteForce.Solve(Puzzles.Easy));

		Assert.Equal("534678912672195348198342567859761423426853791713924856961537284287419635345286179", solution);
	}

	[Theory]
	[InlineData(Puzzles.Easy)]
	[InlineData(Puzzles.XWing)]
	[InlineData(Puzzles.Extreme1)]
	[InlineData(Puzzles.Extreme2)]
	public void EveryStepIsRightUntilThePuzzleIsSolved(string values)
	{
		var grid = LoadWithCandidates(values);

		while (Solver.FindSteps(grid) is { Length: > 0 } steps)
		{
			foreach (var step in steps)
				AssertIsRight(grid, step);
			grid.Apply(steps[0]);
		}

		Assert.All(Unit.Rows.SelectMany(row => row.Cells), cell => Assert.Equal(grid.SolutionAt(cell), grid[cell].Value));
	}

	[Theory]
	[InlineData(Puzzles.Easy, "Singleton nu")]
	[InlineData(Puzzles.Easy, "Singleton caché")]
	[InlineData(Puzzles.Extreme1, "Candidats verrouillés")]
	[InlineData(Puzzles.Extreme1, "Paire nue")]
	[InlineData(Puzzles.Extreme1, "Paire cachée")]
	[InlineData(Puzzles.Extreme1, "Skyscraper")]
	[InlineData(Puzzles.Extreme1, "X-Chain")]
	[InlineData(Puzzles.XWing, "X-Wing")]
	[InlineData(Puzzles.Extreme2, "2-String Kite")]
	[InlineData(Puzzles.Extreme2, "XY-Wing")]
	public void TechniqueIsFound(string values, string technique)
	{
		var grid = LoadWithCandidates(values);
		var techniques = new HashSet<string>();

		while (Solver.FindSteps(grid) is { Length: > 0 } steps)
		{
			techniques.UnionWith(steps.Select(step => step.Technique));
			grid.Apply(steps[0]);
		}

		Assert.Contains(technique, techniques);
	}

	[Fact]
	public void MissingCandidatesAreFilledFirst()
	{
		var grid = new SudokuGrid();
		grid.Load(Puzzles.Extreme1);

		var step = Assert.Single(Solver.FindSteps(grid));
		grid.Apply(step);

		Assert.Equal("Candidats à compléter", step.Technique);
		Assert.All(Unit.Rows.SelectMany(row => row.Cells), cell => Assert.True(grid[cell].Value is not null || grid[cell].Candidates.Count > 0));
	}

	[Fact]
	public void WrongDigitIsReportedThenFixed()
	{
		var grid = LoadWithCandidates(Puzzles.Extreme1);
		var cell = new Position(0, 0);
		var wrongDigit = grid[cell].Candidates.First(digit => digit != grid.SolutionAt(cell));
		grid.ToggleValue(cell.Row, cell.Column, wrongDigit);

		var step = Assert.Single(Solver.FindSteps(grid));
		Assert.Equal([cell], step.CellsToRefill);

		grid.Apply(step);
		Assert.Null(grid[cell].Value);
		Assert.Contains(grid.SolutionAt(cell), grid[cell].Candidates);
	}

	[Fact]
	public void RemovedCandidateIsReportedWithoutRevealingIt()
	{
		var grid = LoadWithCandidates(Puzzles.Extreme1);
		var cell = new Position(0, 0);
		var count = grid[cell].Candidates.Count;
		grid.ToggleCandidate(cell.Row, cell.Column, grid.SolutionAt(cell));

		var step = Assert.Single(Solver.FindSteps(grid));
		Assert.Equal("Candidat manquant", step.Technique);
		Assert.Empty(step.Pattern);

		grid.Apply(step);
		Assert.Equal(count, grid[cell].Candidates.Count);
	}

	[Fact]
	public void ImpossibleCandidateIsRemovedFirst()
	{
		var grid = LoadWithCandidates(Puzzles.Extreme1);
		grid.ToggleCandidate(0, 0, 8);

		var step = Assert.Single(Solver.FindSteps(grid));

		Assert.Equal([new Candidate(new Position(0, 0), 8)], step.Eliminations);
	}

	static SudokuGrid LoadWithCandidates(string values)
	{
		var grid = new SudokuGrid();
		grid.Load(values);
		grid.FillCandidates();
		return grid;
	}

	static void AssertIsRight(SudokuGrid grid, Step step)
	{
		if (step.Placement is Candidate placement)
			Assert.Equal(grid.SolutionAt(placement.Position), placement.Digit);
		Assert.All(step.Eliminations, elimination => Assert.NotEqual(grid.SolutionAt(elimination.Position), elimination.Digit));
		Assert.All(step.Eliminations, elimination => Assert.Contains(elimination.Digit, grid[elimination.Position].Candidates));
	}
}
