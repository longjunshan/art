using Art.Models;

namespace Art.Solving;

/// <summary>
/// An action that moves the puzzle forward, with what is needed to explain and draw it.
/// It either places a digit, removes candidates or refills some cells.
/// </summary>
public record Step(string Technique, string Explanation)
{
	/// <summary>
	/// The digit to place, if any.
	/// </summary>
	public Candidate? Placement { get; init; }

	/// <summary>
	/// The candidates to remove.
	/// </summary>
	public Candidate[] Eliminations { get; init; } = [];

	/// <summary>
	/// The cells to empty and fill again with all their possible candidates, to fix a mistake.
	/// </summary>
	public Position[] CellsToRefill { get; init; } = [];

	/// <summary>
	/// The cells to shade: usually the row, column or box where the technique applies.
	/// </summary>
	public Position[] Cells { get; init; } = [];

	/// <summary>
	/// The candidates that justify the step.
	/// </summary>
	public Candidate[] Pattern { get; init; } = [];

	/// <summary>
	/// The candidates of a chain, in order. The links are alternately strong and weak, starting with a strong one.
	/// </summary>
	public Candidate[] Chain { get; init; } = [];

	/// <summary>
	/// The points lost by a player who looks at the step.
	/// </summary>
	public int Cost { get; init; }

	public string CostText => Cost == 0 ? "Gratuit" : $"−{Cost} pts";

	/// <summary>
	/// What the step does, without revealing where.
	/// </summary>
	public string Effect =>
		CellsToRefill.Length > 0 ? "À corriger"
		: Placement is not null ? "Pose un chiffre"
		: Eliminations.Length == 1 ? "Retire 1 candidat"
		: $"Retire {Eliminations.Length} candidats";

	public void ApplyTo(SudokuGrid grid)
	{
		if (CellsToRefill.Length > 0)
			grid.Refill(CellsToRefill);
		else if (Placement is Candidate placement)
			grid.Place(placement);
		else
			grid.RemoveCandidates(Eliminations);
	}
}
