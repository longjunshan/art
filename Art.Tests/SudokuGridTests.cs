using Art.Models;
using Art.Solving;

namespace Art.Tests;

public class SudokuGridTests
{
	readonly SudokuGrid grid = new();

	public SudokuGridTests() => grid.Load(Puzzles.Easy);

	[Fact]
	public void LoadMarksGivenDigits()
	{
		Assert.True(grid.Cells[0, 0] is { Value: 5, IsGiven: true });
		Assert.True(grid.Cells[0, 2] is { Value: null, IsGiven: false });
	}

	[Fact]
	public void DuplicateDigitsAreInConflict()
	{
		grid.ToggleValue(0, 2, 5);

		Assert.True(grid.HasConflict(0, 0));
		Assert.True(grid.HasConflict(0, 2));
		Assert.False(grid.HasConflict(0, 1));
	}

	[Fact]
	public void PlacingADigitRemovesItFromPeers()
	{
		grid.FillCandidates();
		grid.ToggleValue(0, 2, 4);

		Assert.Empty(grid.Cells[0, 2].Candidates);
		Assert.DoesNotContain(4, Unit.Rows[0].Cells.SelectMany(cell => grid[cell].Candidates));
	}

	[Fact]
	public void UndoRevertsEveryKindOfChange()
	{
		var start = Snapshot();
		grid.FillCandidates();
		grid.ToggleCandidate(0, 2, 1);
		grid.ToggleValue(0, 2, 4);
		grid.Apply(Solver.FindSteps(grid).First());

		for (var i = 0; i < 4; i++)
			grid.Undo();

		Assert.Equal(start, Snapshot());
	}

	string Snapshot() =>
		string.Join("|", grid.Cells.Cast<SudokuCell>().Select(cell => $"{cell.Value}:{string.Concat(cell.Candidates.Order())}"));
}
