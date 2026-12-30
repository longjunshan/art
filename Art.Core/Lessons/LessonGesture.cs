namespace Art.Lessons;

public enum LessonGesture
{
	/// <summary>
	/// Tap a digit of the keypad, to use it on the grid.
	/// </summary>
	SelectDigit,

	/// <summary>
	/// Tap a cell, to fill it with the keypad.
	/// </summary>
	SelectCell,

	/// <summary>
	/// Tap a digit of the keypad, to write it in the selected cell.
	/// </summary>
	EnterDigit,

	/// <summary>
	/// Tap the pencil, so that the next digits are candidates.
	/// </summary>
	TakeNotes,

	/// <summary>
	/// Tap a cell twice.
	/// </summary>
	PlaceDigit,

	/// <summary>
	/// Tap a cell once, to add or remove a candidate.
	/// </summary>
	ToggleCandidate,

	/// <summary>
	/// Tap the light bulb.
	/// </summary>
	AskForHint,

	/// <summary>
	/// Hold a candidate.
	/// </summary>
	StartChain,

	/// <summary>
	/// Tap the next cell of a chain.
	/// </summary>
	ContinueChain
}
