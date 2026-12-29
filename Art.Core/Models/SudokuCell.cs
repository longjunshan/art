namespace Art.Models;

public class SudokuCell
{
	/// <summary>
	/// The definitive digit (1 to 9), or <c>null</c> if the cell is empty.
	/// </summary>
	public int? Value { get; internal set; }

	/// <summary>
	/// Whether the value belongs to the initial puzzle.
	/// </summary>
	public bool IsGiven { get; internal set; }

	/// <summary>
	/// The candidate digits, relevant only while the cell is empty.
	/// </summary>
	public HashSet<int> Candidates { get; } = [];

	public bool IsEmpty => Value is null;
}
