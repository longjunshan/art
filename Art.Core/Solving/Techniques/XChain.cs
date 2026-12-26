using Art.Models;

namespace Art.Solving.Techniques;

/// <summary>
/// A chain of six places for a single digit.
/// </summary>
public class XChain() : Chain("X-Chain", TechniqueLevel.Chains, 6, 6)
{
	protected override bool HasShape(SudokuGrid grid, Candidate[] chain) =>
		HasSingleDigit(chain);
}
