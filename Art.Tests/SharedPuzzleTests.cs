using Art.History;

namespace Art.Tests;

public class SharedPuzzleTests
{
	static readonly PlayerResult Result = new("Emmanuel", 1016, TimeSpan.FromSeconds(754));

	static Game CompletedGame => new()
	{
		Name = "Expert",
		Puzzle = Puzzles.Easy,
		Digits = Puzzles.Easy,
		IsCompleted = true,
		Score = Result.Score,
		PlayTime = Result.PlayTime
	};

	[Fact]
	public void CompletedPuzzleIsSharedWithItsResult()
	{
		var message = SharedPuzzle.CreateMessage(CompletedGame, "Emmanuel");

		Assert.StartsWith("Emmanuel a marqué 1016 points en 12:34, sans astuce, sur la grille « Expert ».", message);
		Assert.Equal(new SharedPuzzle(Puzzles.Easy, "Expert", Result), SharedPuzzle.Parse(message));
	}

	[Fact]
	public void UnfinishedPuzzleIsSharedWithoutResult()
	{
		var message = SharedPuzzle.CreateMessage(Game.Create("Journal du 26", Puzzles.Easy), "Emmanuel");

		Assert.StartsWith("Emmanuel propose la grille « Journal du 26 ».", message);
		Assert.Equal(new SharedPuzzle(Puzzles.Easy, "Journal du 26", null), SharedPuzzle.Parse(message));
	}

	[Fact]
	public void MessageIsFoundInsideAConversation()
	{
		var message = SharedPuzzle.CreateMessage(CompletedGame, "Emmanuel").Replace("\n", "\r\n");
		var conversation = $"[26/12/2026 19:02:15] Emmanuel: {message}\r\n[26/12/2026 19:03:40] Moi: D'accord ; 2 minutes !";

		Assert.Equal(new SharedPuzzle(Puzzles.Easy, "Expert", Result), SharedPuzzle.Parse(conversation));
	}

	[Theory]
	[InlineData("")]
	[InlineData(" ")]
	public void LineBreaksCanBeLost(string replacement)
	{
		var message = SharedPuzzle.CreateMessage(CompletedGame, "Emmanuel").Replace("\n", replacement);

		Assert.Equal(new SharedPuzzle(Puzzles.Easy, "Expert", Result), SharedPuzzle.Parse(message));
	}

	[Fact]
	public void SeparatorsInNamesDoNotBreakTheMessage()
	{
		var game = Game.Create("Facile ; ou pas", Puzzles.Easy);

		Assert.Equal("Facile , ou pas", SharedPuzzle.Parse(SharedPuzzle.CreateMessage(game, "Emmanuel"))?.Name);
	}

	[Theory]
	[InlineData(Puzzles.Easy)]
	[InlineData("Grille du jour : " + Puzzles.Easy + ".")]
	public void DigitsAloneAreAccepted(string message) =>
		Assert.Equal(new SharedPuzzle(Puzzles.Easy, "Grille reçue", null), SharedPuzzle.Parse(message));

	[Fact]
	public void EmptyCellsCanBeDots() =>
		Assert.Equal(Puzzles.Easy, SharedPuzzle.Parse(Puzzles.Easy.Replace('0', '.'))?.Puzzle);

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("On joue ce soir ?")]
	[InlineData("5" + Puzzles.Easy)]
	[InlineData("53007")]
	public void OtherMessagesAreRejected(string? message) => Assert.Null(SharedPuzzle.Parse(message));
}
