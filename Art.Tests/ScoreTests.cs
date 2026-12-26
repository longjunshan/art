using Art.History;
using Art.Models;
using Art.Solving;

namespace Art.Tests;

public class ScoreTests
{
	[Fact]
	public void PuzzleValueIsTheSumOfItsSteps()
	{
		// This puzzle only needs singles: one for each of its 51 empty cells.
		Assert.Equal(51 * TechniqueLevel.Singles.Points(), Score.ValueOf(Puzzles.Easy));
	}

	[Fact]
	public void HarderPuzzleIsWorthMorePoints() =>
		Assert.True(Score.ValueOf(Puzzles.Extreme1) > Score.ValueOf(Puzzles.Easy));

	[Fact]
	public void BonusDoublesTheScoreThenDecreasesWithTime()
	{
		int TotalAfter(double minutes) => Score.Create(600, 0, TimeSpan.FromMinutes(minutes)).Total;

		Assert.Equal(1200, TotalAfter(0));
		Assert.Equal(900, TotalAfter(10));
		Assert.True(TotalAfter(5) > TotalAfter(10));
		Assert.True(TotalAfter(10) > TotalAfter(60));
		Assert.True(TotalAfter(600) >= 600);
	}

	[Fact]
	public void HintsReduceTheScoreAndTheBonus()
	{
		var score = Score.Create(600, 200, TimeSpan.FromMinutes(10));

		Assert.Equal(200, score.HintCost);
		Assert.Equal(200, score.SpeedBonus);
		Assert.Equal(600, score.Total);
	}

	[Fact]
	public void ScoreIsNeverNegative() =>
		Assert.Equal(0, Score.Create(600, 900, TimeSpan.Zero).Total);

	[Fact]
	public void HintsCostThePointsOfTheirTechnique()
	{
		var grid = new SudokuGrid();
		grid.Load(Puzzles.Extreme1);
		Assert.Equal(0, Assert.Single(Solver.FindSteps(grid)).Cost);

		grid.FillCandidates();
		var steps = Solver.FindSteps(grid);
		Assert.All(steps, step => Assert.True(step.Cost > 0));
		Assert.Equal(TechniqueLevel.Singles.Points(), steps.First(step => step.Technique == "Singleton caché").Cost);
		Assert.Equal(TechniqueLevel.LockedCandidates.Points(), steps.First(step => step.Technique == "Candidats verrouillés").Cost);
	}
}
