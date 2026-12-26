using Art.Models;

namespace Art.Solving.Techniques;

/// <summary>
/// A chain of at least four cells with two candidates each.
/// </summary>
public class XYChain() : Chain("XY-Chain", TechniqueLevel.LongChains, 8, 10)
{
	protected override bool HasShape(SudokuGrid grid, Candidate[] chain) =>
		HasSameDigitAtBothEnds(chain) && StrongLinksInsideCells(chain).All(isInside => isInside);
}
