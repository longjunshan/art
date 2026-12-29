namespace Art.Lessons;

public enum LessonGesture
{
	/// <summary>
	/// Tap a digit of the keypad.
	/// </summary>
	SelectDigit,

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
