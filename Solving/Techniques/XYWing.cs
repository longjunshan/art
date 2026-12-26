using Art.Models;

namespace Art.Solving.Techniques;

/// <summary>
/// Three cells with two candidates each, connected to each other.
/// </summary>
public class XYWing() : Chain("XY-Wing", TechniqueLevel.Chains, 6, 6)
{
	protected override bool HasShape(SudokuGrid grid, Candidate[] chain) =>
		HasSameDigitAtBothEnds(chain) && StrongLinksInsideCells(chain).All(isInside => isInside);
}
