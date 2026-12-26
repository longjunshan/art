using Art.Models;

namespace Art.Solving.Techniques;

/// <summary>
/// Two cells with the same two candidates, connected by the two places of one of the digits.
/// </summary>
public class WWing() : Chain("W-Wing", TechniqueLevel.Chains, 6, 6)
{
	protected override bool HasShape(SudokuGrid grid, Candidate[] chain) =>
		HasSameDigitAtBothEnds(chain) && StrongLinksInsideCells(chain) is [true, false, true];
}
