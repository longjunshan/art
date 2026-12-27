using Art.History;
using Art.Models;
using Art.Solving;

namespace Art.Tests;

public sealed class GameSessionTests : IDisposable
{
	readonly string folder = Directory.CreateTempSubdirectory().FullName;
	readonly GameHistory history;
	readonly GameSession session;

	public GameSessionTests()
	{
		history = new GameHistory(Path.Combine(folder, "games.json"), TimeProvider.System);
		session = new GameSession(Game.Create("Facile", Puzzles.Easy), history);
	}

	public void Dispose() => Directory.Delete(folder, recursive: true);

	[Fact]
	public void GameIsSavedFromItsFirstMove()
	{
		Assert.Empty(history.Games);

		session.Grid.FillCandidates();

		Assert.Same(session.Game, Assert.Single(history.Games));
		Assert.Equal(session.Grid.Candidates, session.Game.Candidates);
	}

	[Fact]
	public void ProgressOfTheGameIsRestored()
	{
		session.Grid.ToggleValue(new Position(0, 2), 4);
		session.Grid.FillCandidates();
		session.Chain.Start(session.Grid.CandidatesIn(Position.All).First());

		var resumedSession = new GameSession(session.Game, history);

		Assert.Equal(session.Grid.Digits, resumedSession.Grid.Digits);
		Assert.Equal(session.Chain.Candidates, resumedSession.Chain.Candidates);
	}

	[Fact]
	public void ScoreIsReadyWhenTheLastDigitIsPlaced()
	{
		Score? scoreAtLastDigit = null;
		session.Grid.DigitPlaced += _ => scoreAtLastDigit = session.Score;

		Complete(session.Grid);

		Assert.NotNull(scoreAtLastDigit);
		Assert.True(session.Game.IsCompleted);
		Assert.Equal(scoreAtLastDigit.Total, session.Game.Score);
	}

	[Fact]
	public void FillingTheSolutionCompletesTheGame()
	{
		session.Grid.FillCandidates();

		session.Grid.FillSolution();

		Assert.True(session.Game.IsCompleted);
		Assert.NotNull(session.Score);
		Assert.Equal(session.Grid.Digits, session.Game.Digits);
		Assert.Equal("", session.Game.Candidates);
	}

	[Fact]
	public void ScoreTakesHintsAndPlayTimeIntoAccount()
	{
		var game = Game.Create("Facile", Puzzles.Easy);
		game.PlayTime = TimeSpan.FromMinutes(10);
		var resumedSession = new GameSession(game, history);
		resumedSession.Grid.FillCandidates();
		var hint = Solver.FindSteps(resumedSession.Grid)[0];
		resumedSession.PayForHint(hint);

		Complete(resumedSession.Grid);

		Assert.Equal(Score.Create(Score.ValueOf(Puzzles.Easy), hint.Cost, TimeSpan.FromMinutes(10)), resumedSession.Score);
	}

	[Fact]
	public void ClockStopsWhenThePuzzleIsCompleted()
	{
		session.StartClock();
		Complete(session.Grid);
		var playTime = session.Game.PlayTime;

		Thread.Sleep(20);
		session.UpdatePlayTime();

		Assert.True(playTime > TimeSpan.Zero);
		Assert.Equal(playTime, session.Game.PlayTime);
	}

	static void Complete(SudokuGrid grid)
	{
		foreach (var cell in Position.All.Where(cell => grid[cell].IsEmpty))
			grid.ToggleValue(cell, grid.SolutionAt(cell));
	}
}
