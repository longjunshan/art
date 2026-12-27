using Art.Models;
using Art.Solving;
using Art.Solving.Techniques;

namespace Art.Tests;

public class SolverTests
{
	[Fact]
	public void BruteForceFindsTheSolution()
	{
		Assert.Equal("534678912672195348198342567859761423426853791713924856961537284287419635345286179", BruteForce.Solve(Puzzles.Easy));
	}

	[Theory]
	[InlineData(Puzzles.Easy)]
	[InlineData(Puzzles.XWing)]
	[InlineData(Puzzles.Extreme1)]
	[InlineData(Puzzles.Extreme2)]
	public void EveryStepIsRightUntilThePuzzleIsSolved(string puzzle)
	{
		var grid = CreateWithCandidates(puzzle);

		while (Solver.FindSteps(grid) is { Length: > 0 } steps)
		{
			foreach (var step in steps)
				AssertIsRight(grid, step);
			steps[0].ApplyTo(grid);
		}

		Assert.All(Position.All, cell => Assert.Equal(grid.SolutionAt(cell), grid[cell].Value));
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
	public void TechniqueIsFound(string puzzle, string technique)
	{
		var grid = CreateWithCandidates(puzzle);
		var techniques = new HashSet<string>();

		while (Solver.FindSteps(grid) is { Length: > 0 } steps)
		{
			techniques.UnionWith(steps.Select(step => step.Technique));
			steps[0].ApplyTo(grid);
		}

		Assert.Contains(technique, techniques);
	}

	[Fact]
	public void AdvancedStepsInARowAreASingleBottleneck()
	{
		var (easy, advanced) = (new NakedSingle(), new XYWing());

		Assert.Equal(2, new Resolution([advanced, advanced, easy, easy, advanced, easy], true).BottleneckCount);
		Assert.Equal(0, new Resolution([easy, easy], true).BottleneckCount);
	}

	[Fact]
	public void MissingCandidatesAreFilledFirst()
	{
		var grid = new SudokuGrid(Puzzles.Extreme1);

		var step = Assert.Single(Solver.FindSteps(grid));
		step.ApplyTo(grid);

		Assert.Equal("Candidats à compléter", step.Technique);
		Assert.All(Position.All, cell => Assert.True(grid[cell].Value is not null || grid[cell].Candidates.Count > 0));
	}

	[Fact]
	public void WrongDigitIsReportedThenFixed()
	{
		var grid = CreateWithCandidates(Puzzles.Extreme1);
		var cell = new Position(0, 0);
		var wrongDigit = grid[cell].Candidates.First(digit => digit != grid.SolutionAt(cell));
		grid.ToggleValue(cell, wrongDigit);

		var step = Assert.Single(Solver.FindSteps(grid));
		Assert.Equal([cell], step.CellsToRefill);

		step.ApplyTo(grid);
		Assert.Null(grid[cell].Value);
		Assert.Contains(grid.SolutionAt(cell), grid[cell].Candidates);
	}

	[Fact]
	public void RemovedCandidateIsReportedWithoutRevealingIt()
	{
		var grid = CreateWithCandidates(Puzzles.Extreme1);
		var cell = new Position(0, 0);
		var count = grid[cell].Candidates.Count;
		grid.ToggleCandidate(cell, grid.SolutionAt(cell));

		var step = Assert.Single(Solver.FindSteps(grid));
		Assert.Equal("Candidat manquant", step.Technique);
		Assert.Empty(step.Pattern);

		step.ApplyTo(grid);
		Assert.Equal(count, grid[cell].Candidates.Count);
	}

	[Fact]
	public void ImpossibleCandidateIsRemovedFirst()
	{
		var grid = CreateWithCandidates(Puzzles.Extreme1);
		grid.ToggleCandidate(new Position(0, 0), 8);

		var step = Assert.Single(Solver.FindSteps(grid));

		Assert.Equal([new Candidate(new Position(0, 0), 8)], step.Eliminations);
	}

	[Theory]
	[InlineData(Puzzles.Easy)]
	[InlineData(Puzzles.Extreme1)]
	public void EndingIsFoundWhenNineObviousCellsAreLeft(string puzzle)
	{
		var grid = CreateAlmostSolved(puzzle, emptyCells: 10);
		Assert.Empty(Solver.FindEnding(grid));

		var lastCell = Position.All.First(cell => grid[cell].IsEmpty);
		grid.ToggleValue(lastCell, grid.SolutionAt(lastCell));
		var ending = Solver.FindEnding(grid);

		Assert.Equal(Position.All.Where(cell => grid[cell].IsEmpty), ending.OrderBy(cell => cell.Index));
		foreach (var cell in ending)
		{
			Assert.Single(SudokuGrid.AllDigits, digit => !grid.IsUsedByPeer(cell, digit));
			grid.ToggleValue(cell, grid.SolutionAt(cell));
		}
	}

	[Fact]
	public void EndingIsNotFoundUntilWrongDigitsAreFixed()
	{
		var grid = CreateAlmostSolved(Puzzles.Easy, emptyCells: 5);
		var cell = Position.All.First(cell => grid[cell].IsEmpty);

		grid.ToggleValue(cell, grid.SolutionAt(cell) % 9 + 1);
		Assert.Empty(Solver.FindEnding(grid));

		grid.ToggleValue(cell, grid.SolutionAt(cell));
		Assert.Equal(4, Solver.FindEnding(grid).Length);
	}

	static SudokuGrid CreateAlmostSolved(string puzzle, int emptyCells)
	{
		var grid = new SudokuGrid(puzzle);
		foreach (var cell in Position.All.Where(cell => grid[cell].IsEmpty).SkipLast(emptyCells).ToArray())
			grid.ToggleValue(cell, grid.SolutionAt(cell));
		return grid;
	}

	static SudokuGrid CreateWithCandidates(string puzzle)
	{
		var grid = new SudokuGrid(puzzle);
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
