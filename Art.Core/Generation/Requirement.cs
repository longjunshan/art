using Art.Solving;

namespace Art.Generation;

/// <summary>
/// How many steps of the solution must use some techniques.
/// </summary>
public record Requirement(ITechnique[] Techniques, int MinSteps, int MaxSteps = int.MaxValue)
{
	public bool IsMetBy(Resolution resolution)
	{
		var stepCount = resolution.Techniques.Count(Techniques.Contains);
		return stepCount >= MinSteps && stepCount <= MaxSteps;
	}
}
