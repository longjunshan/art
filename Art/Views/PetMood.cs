namespace Art.Views;

/// <summary>
/// What a pet does, depending on the game.
/// </summary>
public enum PetMood
{
	/// <summary>
	/// It blinks from time to time.
	/// </summary>
	Calm,

	/// <summary>
	/// A digit has been placed. The pet doesn't look happy, because the digit may be wrong.
	/// </summary>
	Hopping,

	/// <summary>
	/// A row, a column or a box is complete.
	/// </summary>
	Proud,

	/// <summary>
	/// The digit is already in the same row, column or box.
	/// </summary>
	Worried,

	/// <summary>
	/// The player is looking at a hint or drawing a chain.
	/// </summary>
	Thinking,

	/// <summary>
	/// The game is on pause, or the player hasn't done anything for a while.
	/// </summary>
	Asleep,

	/// <summary>
	/// The puzzle is completed.
	/// </summary>
	Partying
}
