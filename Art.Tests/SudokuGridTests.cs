using Art.Models;
using Art.Solving;

namespace Art.Tests;

public class SudokuGridTests
{
	readonly SudokuGrid grid = new(Puzzles.Easy);

	[Fact]
	public void NewGridHoldsTheGivenDigits()
	{
		Assert.True(grid[new(0, 0)] is { Value: 5, IsGiven: true });
		Assert.True(grid[new(0, 2)] is { Value: null, IsGiven: false });
	}

	[Fact]
	public void DuplicateDigitsAreInConflict()
	{
		grid.ToggleValue(new(0, 2), 5);

		Assert.True(grid.HasConflict(new(0, 0)));
		Assert.True(grid.HasConflict(new(0, 2)));
		Assert.False(grid.HasConflict(new(0, 1)));
	}

	[Fact]
	public void PlacingADigitRemovesItFromPeers()
	{
		grid.FillCandidates();
		grid.ToggleValue(new(0, 2), 4);

		Assert.Empty(grid[new(0, 2)].Candidates);
		Assert.DoesNotContain(4, Unit.Rows[0].Cells.SelectMany(cell => grid[cell].Candidates));
	}

	[Fact]
	public void UndoRevertsEveryKindOfChange()
	{
		var start = Snapshot();
		grid.FillCandidates();
		grid.ToggleCandidate(new(0, 2), 1);
		grid.ToggleValue(new(0, 2), 4);
		Solver.FindSteps(grid).First().ApplyTo(grid);

		for (var i = 0; i < 4; i++)
			grid.Undo();

		Assert.Equal(start, Snapshot());
	}

	[Fact]
	public void RestartKeepsOnlyTheGivenDigitsAndCanBeUndone()
	{
		var start = Snapshot();
		Assert.True(grid.IsUntouched);

		grid.FillCandidates();
		grid.ToggleValue(new(0, 2), 4);
		var progress = Snapshot();
		Assert.False(grid.IsUntouched);

		grid.Restart();
		Assert.Equal(start, Snapshot());
		Assert.True(grid.IsUntouched);

		grid.Undo();
		Assert.Equal(progress, Snapshot());
	}

	[Fact]
	public void UnitIsCompleteWhenFullWithoutDuplicates()
	{
		var solution = BruteForce.Solve(Puzzles.Easy);
		foreach (var column in new[] { 2, 3, 5, 6, 7 })
		{
			Assert.False(grid.IsComplete(Unit.Rows[0]));
			grid.ToggleValue(new(0, column), solution[column] - '0');
		}
		Assert.False(grid.IsComplete(Unit.Rows[0]));

		grid.ToggleValue(new(0, 8), 1);
		Assert.False(grid.IsComplete(Unit.Rows[0]));

		grid.ToggleValue(new(0, 8), solution[8] - '0');
		Assert.True(grid.IsComplete(Unit.Rows[0]));
		Assert.False(grid.IsComplete(Unit.Columns[0]));
	}

	[Fact]
	public void DigitIsCompleteWhenPlacedNineTimesWithoutDuplicates()
	{
		// The puzzle already has three 5s.
		Assert.Equal(6, grid.RemainingCount(5));

		var missingCells = Position.All.Where(cell => grid[cell].Value is null && grid.SolutionAt(cell) == 5).ToArray();
		foreach (var cell in missingCells[1..])
			grid.ToggleValue(cell, 5);
		Assert.Equal(1, grid.RemainingCount(5));
		Assert.False(grid.IsComplete(5));

		var wrongCell = Position.All.First(cell => grid[cell].Value is null && cell != missingCells[0]);
		grid.ToggleValue(wrongCell, 5);
		Assert.Equal(0, grid.RemainingCount(5));
		Assert.False(grid.IsComplete(5));

		grid.Undo();
		grid.ToggleValue(missingCells[0], 5);
		Assert.Equal(0, grid.RemainingCount(5));
		Assert.True(grid.IsComplete(5));
	}

	[Fact]
	public void OnlyPlacedDigitsAreNotified()
	{
		var positions = new List<Position>();
		grid.DigitPlaced += positions.Add;

		grid.FillCandidates();
		grid.ToggleCandidate(new(0, 2), 1);
		grid.ToggleValue(new(0, 2), 4);
		grid.ToggleValue(new(0, 2), 4);
		grid.Undo();

		Assert.Equal([new Position(0, 2)], positions);
	}

	string Snapshot() => $"{grid.Digits} {grid.Candidates}";
}
