namespace Art.Models;

public class SudokuCell
{
	/// <summary>
	/// The definitive digit (1 to 9), or <c>null</c> if the cell is not filled.
	/// </summary>
	public int? Value { get; set; }

	/// <summary>
	/// Whether the value belongs to the initial puzzle.
	/// </summary>
	public bool IsGiven { get; set; }

	/// <summary>
	/// The candidate digits, relevant only while the cell has no value.
	/// </summary>
	public HashSet<int> Candidates { get; } = [];
}
