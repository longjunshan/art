using Art.Solving;

namespace Art.Generation;

/// <summary>
/// How many steps of the solution must use some techniques.
/// </summary>
public record Requirement(ITechnique[] Techniques, int MinSteps, int MaxSteps = int.MaxValue);
