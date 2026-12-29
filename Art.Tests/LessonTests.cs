using Art.Lessons;
using Art.Models;
using Art.Solving;

namespace Art.Tests;

public class LessonTests
{
	public static TheoryData<Lesson> Lessons => [.. Lesson.All];

	[Theory]
	[MemberData(nameof(Lessons))]
	public void GridHasASingleSolutionAndNoMistake(Lesson lesson)
	{
		var grid = CreateGrid(lesson);

		Assert.True(BruteForce.HasUniqueSolution(lesson.Puzzle));
		Assert.DoesNotContain(Position.All, grid.IsWrong);
		Assert.All(
			Position.All.Where(cell => grid[cell].Candidates.Count > 0),
			cell => Assert.Contains(grid.SolutionAt(cell), grid[cell].Candidates));
	}

	[Theory]
	[MemberData(nameof(Lessons))]
	public void EveryGestureIsPossible(Lesson lesson)
	{
		var grid = CreateGrid(lesson);
		var chain = new ChainNote(grid);

		foreach (var (gesture, _, digit, cell) in lesson.Steps)
		{
			switch (gesture)
			{
				case LessonGesture.PlaceDigit:
					Assert.Equal(grid.SolutionAt(cell), digit);
					grid.ToggleValue(cell, digit);
					break;

				case LessonGesture.ToggleCandidate:
					Assert.True(grid[cell].IsEmpty);
					grid.ToggleCandidate(cell, digit);
					break;

				case LessonGesture.StartChain:
					Assert.Contains(digit, grid[cell].Candidates);
					chain.Start(new Candidate(cell, digit));
					break;

				case LessonGesture.ContinueChain:
					Assert.True(chain.ContinueTo(cell));
					break;
			}
		}
	}

	[Fact]
	public void ChainOfTheLessonProvesTheElimination()
	{
		var grid = CreateGrid(Lesson.Chains);
		Candidate[] candidates = [.. Lesson.Chains.Steps.Select(step => new Candidate(step.Cell, step.Digit))];
		var (chain, eliminated) = (candidates[..^1], candidates[^1]);

		Assert.Equal(4, chain.Length);
		Assert.True(Links.AreStronglyLinked(grid, chain[0], chain[1]));
		Assert.True(Links.AreWeaklyLinked(chain[1], chain[2]));
		Assert.True(Links.AreStronglyLinked(grid, chain[2], chain[3]));
		Assert.True(Links.AreWeaklyLinked(chain[0], eliminated));
		Assert.True(Links.AreWeaklyLinked(chain[3], eliminated));
		Assert.Contains(eliminated.Digit, grid[eliminated.Position].Candidates);
	}

	static SudokuGrid CreateGrid(Lesson lesson)
	{
		var grid = new SudokuGrid(lesson.Puzzle);
		grid.Restore(lesson.Digits, lesson.Candidates);
		return grid;
	}
}
