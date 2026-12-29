using System.Text.Json.Serialization;
using Art.Generation;
using Art.Models;
using Art.Solving;

namespace Art.History;

/// <summary>
/// A game started by the player, with its progress.
/// </summary>
public class Game
{
	/// <summary>
	/// The name of the level, or the name chosen by the player who has entered the puzzle.
	/// </summary>
	[JsonPropertyName("Difficulty")]
	public required string Name { get; set; }

	/// <summary>
	/// Whether the puzzle has been entered by someone, instead of being created for a level.
	/// </summary>
	public bool IsPersonal => Difficulty.Find(Name) is null;

	/// <summary>
	/// The given digits.
	/// </summary>
	[JsonPropertyName("Values")]
	public required string Puzzle { get; init; }

	/// <summary>
	/// The given digits and those entered by the player.
	/// </summary>
	public required string Digits { get; set; }

	/// <summary>
	/// The candidates entered by the player, in the format of <see cref="SudokuGrid.Candidates"/>.
	/// </summary>
	public string Candidates { get; set; } = "";

	/// <summary>
	/// The chain drawn by the player, in the format of <see cref="ChainNote.Text"/>.
	/// </summary>
	public string Chain { get; set; } = "";

	public bool IsCompleted { get; set; }

	/// <summary>
	/// The days when the player made at least one move.
	/// </summary>
	public List<DateOnly> PlayedDays { get; init; } = [];

	/// <summary>
	/// The time spent on the puzzle. It is zero for the games saved before the clock existed.
	/// </summary>
	public TimeSpan PlayTime { get; set; }

	/// <summary>
	/// The points lost by looking at hints.
	/// </summary>
	public int HintCost { get; set; }

	/// <summary>
	/// The points earned, once the puzzle is completed. The games completed before the score existed have none.
	/// </summary>
	public int? Score { get; set; }

	/// <summary>
	/// The result of someone else on the same puzzle, received in a message.
	/// </summary>
	public PlayerResult? Opponent { get; set; }

	public bool HasPlayTime => PlayTime > TimeSpan.Zero;

	public string PlayTimeText => PlayTime.ToClockText();

	/// <summary>
	/// The time spent on the puzzle, followed by the score if there is one.
	/// </summary>
	public string ResultText => Score is null ? PlayTimeText : $"{PlayTimeText} · {Score} points";

	public bool HasOpponent => Opponent is not null;

	/// <summary>
	/// The outcome of the challenge, once both players have a score.
	/// </summary>
	public string? ComparisonText => (Score - Opponent?.Score) switch
	{
		null => null,
		> 0 and var lead => $"Vous gagnez de {lead} !",
		-1 => "Il vous manque 1 point",
		< 0 and var lead => $"Il vous manque {-lead} points",
		_ => "Égalité parfaite !"
	};

	/// <summary>
	/// The result of the opponent, followed by the outcome on a second line.
	/// </summary>
	public string? OpponentText => ComparisonText is null ? Opponent?.Text : $"{Opponent?.Text}\n{ComparisonText}";

	/// <summary>
	/// The state of the game, followed by the score or the time if there is one.
	/// </summary>
	public string ProgressText => (IsCompleted ? "Terminée" : "En cours")
		+ (Score is not null ? $" · {Score} points" : HasPlayTime ? $" · {PlayTimeText}" : "");

	/// <summary>
	/// The state of the game and what the player can do with it.
	/// </summary>
	public string Status => IsCompleted ? "Terminée · Rejouer" : "En cours · Reprendre";

	/// <summary>
	/// Returns the game itself if it can be continued, or a new game with the same puzzle.
	/// </summary>
	public Game ResumeOrRestart() => IsCompleted ? Create(Name, Puzzle) : this;

	public static Game Create(string name, string puzzle) =>
		new() { Name = name, Puzzle = puzzle, Digits = puzzle };
}
