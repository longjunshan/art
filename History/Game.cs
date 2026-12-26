using System.Text.Json.Serialization;

namespace Art.History;

/// <summary>
/// A game started by the player, with its progress.
/// </summary>
public class Game
{
	/// <summary>
	/// The name of the level.
	/// </summary>
	public required string Difficulty { get; init; }

	/// <summary>
	/// The 81 digits of the puzzle, row by row, with 0 for the empty cells.
	/// </summary>
	public required string Values { get; init; }

	/// <summary>
	/// The digits of the grid, including those entered by the player, in the same format as <see cref="Values"/>.
	/// </summary>
	public required string Digits { get; set; }

	/// <summary>
	/// The candidates of the 81 cells, separated by commas, or an empty string if there are none.
	/// </summary>
	public string Candidates { get; set; } = "";

	public bool IsCompleted { get; set; }

	/// <summary>
	/// The days when the player made at least one move.
	/// </summary>
	public List<DateOnly> PlayedDays { get; init; } = [];

	/// <summary>
	/// The state of the game and what the player can do with it.
	/// </summary>
	[JsonIgnore]
	public string Status => IsCompleted ? "Terminée · Rejouer" : "En cours · Reprendre";

	/// <summary>
	/// Returns the game itself if it can be continued, or a new game with the same puzzle.
	/// </summary>
	public Game ResumeOrRestart() => IsCompleted ? Create(Difficulty, Values) : this;

	public static Game Create(string difficulty, string values) =>
		new() { Difficulty = difficulty, Values = values, Digits = values };
}
