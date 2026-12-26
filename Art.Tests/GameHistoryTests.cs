using Art.History;
using Art.Models;
using Art.Solving;

namespace Art.Tests;

public sealed class GameHistoryTests : IDisposable
{
	static readonly DateOnly Today = new(2026, 12, 26);

	readonly string folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

	string FilePath => Path.Combine(folder, "games.json");

	public void Dispose()
	{
		if (Directory.Exists(folder))
			Directory.Delete(folder, recursive: true);
	}

	[Fact]
	public void GamesAreKeptInTheFile()
	{
		var game = Game.Create("Expert", Puzzles.Easy);
		game.Candidates = "12,3";
		game.IsCompleted = true;
		new GameHistory(FilePath).Save(game, Today);

		var savedGame = Assert.Single(new GameHistory(FilePath).Games);

		Assert.Equal("Expert", savedGame.Difficulty);
		Assert.Equal(Puzzles.Easy, savedGame.Values);
		Assert.Equal(Puzzles.Easy, savedGame.Digits);
		Assert.Equal("12,3", savedGame.Candidates);
		Assert.True(savedGame.IsCompleted);
		Assert.Equal([Today], savedGame.PlayedDays);
	}

	[Fact]
	public void GameIsListedOnEveryDayItWasPlayed()
	{
		var history = new GameHistory(FilePath);
		var game = Game.Create("Facile", Puzzles.Easy);
		history.Save(game, Today.AddDays(-1));
		history.Save(game, Today);
		history.Save(game, Today);

		Assert.Same(game, Assert.Single(history.PlayedOn(Today)));
		Assert.Same(game, Assert.Single(history.PlayedOn(Today.AddDays(-1))));
		Assert.Empty(history.PlayedOn(Today.AddDays(-2)));
	}

	[Fact]
	public void OnlyACompletedGameIsRestarted()
	{
		var game = Game.Create("Facile", Puzzles.Easy);
		game.Digits = game.Digits.Replace('0', '1');
		Assert.Same(game, game.ResumeOrRestart());

		game.IsCompleted = true;
		var newGame = game.ResumeOrRestart();

		Assert.NotSame(game, newGame);
		Assert.Equal(game.Values, newGame.Digits);
		Assert.False(newGame.IsCompleted);
	}

	[Theory]
	[InlineData(0)]
	[InlineData(0, -2)]
	[InlineData(1, -1)]
	[InlineData(1, 0, -2)]
	[InlineData(3, 0, -1, -2, -4)]
	[InlineData(2, -1, -2)]
	public void StreakCountsConsecutiveDays(int expected, params int[] days)
	{
		var history = new GameHistory(FilePath);
		foreach (var day in days)
			history.Save(Game.Create("Facile", Puzzles.Easy), Today.AddDays(day));

		Assert.Equal(expected, history.GetStreak(Today));
	}

	[Fact]
	public void ProgressIsRestored()
	{
		var grid = new SudokuGrid();
		grid.Load(Puzzles.Extreme1);
		grid.FillCandidates();
		grid.Apply(Solver.FindSteps(grid)[0]);
		grid.ToggleCandidate(0, 0, 1);

		var restoredGrid = new SudokuGrid();
		restoredGrid.Load(Puzzles.Extreme1);
		restoredGrid.Restore(grid.Digits, grid.Candidates);

		Assert.Equal(grid.Digits, restoredGrid.Digits);
		Assert.Equal(grid.Candidates, restoredGrid.Candidates);
		foreach (var cell in Unit.Rows.SelectMany(row => row.Cells))
		{
			Assert.Equal(grid[cell].IsGiven, restoredGrid[cell].IsGiven);
			Assert.True(grid[cell].Candidates.SetEquals(restoredGrid[cell].Candidates));
		}
	}

	[Fact]
	public void UntouchedGridHasTheStateOfANewGame()
	{
		var game = Game.Create("Facile", Puzzles.Easy);
		var grid = new SudokuGrid();
		grid.Load(game.Values);
		grid.Restore(game.Digits, game.Candidates);

		Assert.Equal(game.Digits, grid.Digits);
		Assert.Equal(game.Candidates, grid.Candidates);
	}
}
