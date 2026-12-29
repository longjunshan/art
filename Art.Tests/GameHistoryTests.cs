using Art.History;
using Art.Models;
using Art.Solving;

namespace Art.Tests;

public sealed class GameHistoryTests : IDisposable
{
	static readonly DateOnly Today = new(2026, 12, 26);

	static readonly PlayerResult CamilleResult = new("Camille", 980, new TimeSpan(0, 14, 2));

	readonly TestClock clock = new(Today);
	readonly string folder = Directory.CreateTempSubdirectory().FullName;

	string FilePath => Path.Combine(folder, "games.json");

	public void Dispose() => Directory.Delete(folder, recursive: true);

	[Fact]
	public void GamesAreKeptInTheFile()
	{
		var game = Game.Create("Expert", Puzzles.Easy);
		game.Candidates = "12,3";
		game.IsCompleted = true;
		LoadHistory().Save(game);

		var savedGame = Assert.Single(LoadHistory().Games);

		Assert.Equal("Expert", savedGame.Name);
		Assert.Equal(Puzzles.Easy, savedGame.Puzzle);
		Assert.Equal(Puzzles.Easy, savedGame.Digits);
		Assert.Equal("12,3", savedGame.Candidates);
		Assert.True(savedGame.IsCompleted);
		Assert.Equal([Today], savedGame.PlayedDays);
	}

	[Fact]
	public void PlayTimeIsKeptInTheFile()
	{
		var history = LoadHistory();
		var game = Game.Create("Expert", Puzzles.Easy);
		history.Save(game);
		game.PlayTime = new TimeSpan(1, 2, 3);
		history.SaveIfStarted(game);

		var savedGame = Assert.Single(LoadHistory().Games);

		Assert.Equal(new TimeSpan(1, 2, 3), savedGame.PlayTime);
		Assert.Equal([Today], savedGame.PlayedDays);
	}

	[Fact]
	public void PlayTimeOfAGameWithoutMovesIsNotSaved()
	{
		var history = LoadHistory();
		history.SaveIfStarted(Game.Create("Expert", Puzzles.Easy));

		Assert.Empty(history.Games);
		Assert.False(File.Exists(FilePath));
	}

	[Fact]
	public void ScoreIsKeptInTheFile()
	{
		var game = Game.Create("Expert", Puzzles.Easy);
		(game.PlayTime, game.HintCost, game.Score) = (new TimeSpan(0, 12, 34), 30, 650);
		LoadHistory().Save(game);

		var savedGame = Assert.Single(LoadHistory().Games);

		Assert.Equal(30, savedGame.HintCost);
		Assert.Equal(650, savedGame.Score);
		Assert.Equal("12:34 · 650 points", savedGame.ResultText);
	}

	[Fact]
	public void GamesSavedBeforeTheClockCanStillBeRead()
	{
		File.WriteAllText(FilePath, $$"""
			[{"Difficulty":"Expert","Values":"{{Puzzles.Easy}}","Digits":"{{Puzzles.Easy}}","Candidates":"","IsCompleted":true,"PlayedDays":["2026-12-26"]}]
			""");

		var game = Assert.Single(LoadHistory().Games);

		Assert.True(game.IsCompleted);
		Assert.False(game.HasPlayTime);
		Assert.Null(game.Score);
	}

	[Theory]
	[InlineData(0, "00:00")]
	[InlineData(59.9, "00:59")]
	[InlineData(754, "12:34")]
	[InlineData(3723, "1:02:03")]
	[InlineData(90061, "25:01:01")]
	public void PlayTimeIsShownInHoursMinutesAndSeconds(double seconds, string expected)
	{
		var game = Game.Create("Expert", Puzzles.Easy);
		game.PlayTime = TimeSpan.FromSeconds(seconds);

		Assert.Equal(expected, game.PlayTimeText);
	}

	[Fact]
	public void GameIsListedOnEveryDayItWasPlayed()
	{
		var history = LoadHistory();
		var game = Game.Create("Facile", Puzzles.Easy);
		foreach (var day in new[] { Today.AddDays(-1), Today, Today })
		{
			clock.Today = day;
			history.Save(game);
		}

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
		(game.PlayTime, game.HintCost, game.Score) = (TimeSpan.FromMinutes(5), 30, 650);
		var newGame = game.ResumeOrRestart();

		Assert.NotSame(game, newGame);
		Assert.Equal(game.Puzzle, newGame.Digits);
		Assert.False(newGame.IsCompleted);
		Assert.False(newGame.HasPlayTime);
		Assert.Equal(0, newGame.HintCost);
		Assert.Null(newGame.Score);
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
		var history = LoadHistory();
		foreach (var day in days)
		{
			clock.Today = Today.AddDays(day);
			history.Save(Game.Create("Facile", Puzzles.Easy));
		}
		clock.Today = Today;

		Assert.Equal(expected, history.GetStreak());
	}

	[Fact]
	public void ProgressIsRestored()
	{
		var grid = new SudokuGrid(Puzzles.Extreme1);
		grid.FillCandidates();
		Solver.FindSteps(grid)[0].ApplyTo(grid);
		grid.ToggleCandidate(new(0, 0), 1);

		var restoredGrid = new SudokuGrid(Puzzles.Extreme1);
		restoredGrid.Restore(grid.Digits, grid.Candidates);

		Assert.Equal(grid.Digits, restoredGrid.Digits);
		Assert.Equal(grid.Candidates, restoredGrid.Candidates);
		foreach (var cell in Position.All)
		{
			Assert.Equal(grid[cell].IsGiven, restoredGrid[cell].IsGiven);
			Assert.True(grid[cell].Candidates.SetEquals(restoredGrid[cell].Candidates));
		}
	}

	[Fact]
	public void UntouchedGridHasTheStateOfANewGame()
	{
		var game = Game.Create("Facile", Puzzles.Easy);
		var grid = new SudokuGrid(game.Puzzle);
		grid.Restore(game.Digits, game.Candidates);

		Assert.Equal(game.Digits, grid.Digits);
		Assert.Equal(game.Candidates, grid.Candidates);
	}

	[Fact]
	public void FirstGameOfAPuzzleIsTheOneToCompare()
	{
		var history = LoadHistory();
		var firstGame = Game.Create("Facile", Puzzles.Easy);
		firstGame.IsCompleted = true;
		history.Save(firstGame);
		var secondGame = firstGame.ResumeOrRestart();
		history.Save(secondGame);

		Assert.Same(firstGame, history.FindFirstGame(Puzzles.Easy));
		Assert.Same(secondGame, history.FindLastGame(Puzzles.Easy));
		Assert.Null(history.FindFirstGame(Puzzles.Extreme1));
		Assert.Null(history.FindLastGame(Puzzles.Extreme1));
	}

	[Theory]
	[InlineData(null, "Camille : 980 points en 14:02")]
	[InlineData(1016, "Camille : 980 points en 14:02\nVous gagnez de 36 !")]
	[InlineData(950, "Camille : 980 points en 14:02\nIl vous manque 30 points")]
	[InlineData(980, "Camille : 980 points en 14:02\nÉgalité parfaite !")]
	public void OpponentIsSavedAndCompared(int? score, string expectedText)
	{
		var game = Game.Create("Facile", Puzzles.Easy);
		game.Score = score;
		game.Opponent = CamilleResult;
		LoadHistory().Save(game);

		Assert.Equal(expectedText, Assert.Single(LoadHistory().Games).OpponentText);
	}

	[Fact]
	public void SenderOfAPuzzleBecomesTheOpponent()
	{
		var history = LoadHistory();
		var game = Game.Create("Facile", Puzzles.Easy);
		history.Save(game);

		var receivedGame = history.Receive(new SharedPuzzle(Puzzles.Easy, "Facile", CamilleResult), "Dominique");

		Assert.Same(game, receivedGame);
		Assert.Equal(CamilleResult, Assert.Single(LoadHistory().Games).Opponent);
	}

	[Fact]
	public void PlayerIsNotTheirOwnOpponent()
	{
		var game = LoadHistory().Receive(new SharedPuzzle(Puzzles.Easy, "Facile", CamilleResult), "Camille");

		Assert.Null(game.Opponent);
	}

	[Fact]
	public void UnknownPuzzleIsReceivedAsANewGame()
	{
		var history = LoadHistory();

		var game = history.Receive(new SharedPuzzle(Puzzles.Easy, "Facile", CamilleResult), "Dominique");

		Assert.Equal(("Facile", Puzzles.Easy, CamilleResult), (game.Name, game.Digits, game.Opponent));
		Assert.Empty(history.Games);
	}

	[Fact]
	public void PersonalPuzzlesAreListedOnceFromTheMostRecent()
	{
		var history = LoadHistory();
		var firstGame = Game.Create("Journal", Puzzles.Easy);
		firstGame.IsCompleted = true;
		clock.Today = Today.AddDays(-3);
		history.Save(firstGame);
		history.Save(Game.Create("Expert", Puzzles.Extreme1));
		clock.Today = Today.AddDays(-1);
		var otherGame = Game.Create("Magazine", Puzzles.Extreme1);
		history.Save(otherGame);
		clock.Today = Today;
		var secondGame = firstGame.ResumeOrRestart();
		history.Save(secondGame);

		Assert.Equal(
			[new PersonalPuzzle(otherGame, Today.AddDays(-1)), new PersonalPuzzle(secondGame, Today.AddDays(-3))],
			history.GetPersonalPuzzles());
	}

	[Fact]
	public void PuzzleIsRenamedInAllItsGames()
	{
		var history = LoadHistory();
		var game = Game.Create("Grille saisie", Puzzles.Easy);
		game.IsCompleted = true;
		history.Save(game);
		history.Save(game.ResumeOrRestart());
		history.Save(Game.Create("Magazine", Puzzles.Extreme1));
		clock.Today = Today.AddDays(1);

		history.Rename(Puzzles.Easy, "Journal");

		Assert.Equal(["Journal", "Journal", "Magazine"], LoadHistory().Games.Select(game => game.Name));
		Assert.Empty(history.PlayedOn(clock.Today));
	}

	[Theory]
	[InlineData(false, 0, null, "En cours")]
	[InlineData(false, 522, null, "En cours · 08:42")]
	[InlineData(true, 0, null, "Terminée")]
	[InlineData(true, 522, 650, "Terminée · 650 points")]
	public void ProgressIsDescribed(bool isCompleted, int seconds, int? score, string expected)
	{
		var game = Game.Create("Journal", Puzzles.Easy);
		(game.IsCompleted, game.PlayTime, game.Score) = (isCompleted, TimeSpan.FromSeconds(seconds), score);

		Assert.Equal(expected, game.ProgressText);
	}

	[Theory]
	[InlineData("")]
	[InlineData("[{\"Difficulty\":\"Exp")]
	[InlineData("null")]
	public void DamagedFileDoesNotPreventTheAppFromStarting(string content)
	{
		File.WriteAllText(FilePath, content);

		var history = LoadHistory();
		history.Save(Game.Create("Facile", Puzzles.Easy));

		Assert.Single(LoadHistory().Games);
	}

	GameHistory LoadHistory() => new(FilePath, clock);
}
