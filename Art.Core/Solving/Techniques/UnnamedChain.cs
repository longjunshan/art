using Art.Models;

namespace Art.Solving.Techniques;

/// <summary>
/// Any other chain.
/// </summary>
public class UnnamedChain(int minLength, int maxLength) : Chain("Chaîne alternée", TechniqueLevel.HintsOnly, minLength, maxLength)
{
	protected override bool HasShape(SudokuGrid grid, Candidate[] chain) => true;
}
