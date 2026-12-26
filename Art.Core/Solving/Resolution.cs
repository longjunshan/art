namespace Art.Solving;

/// <summary>
/// The techniques used to solve a puzzle, one for each step.
/// </summary>
/// <param name="Techniques">The technique of each step, in order.</param>
/// <param name="IsComplete">Whether these techniques were enough to solve the whole puzzle.</param>
public record Resolution(IReadOnlyList<ITechnique> Techniques, bool IsComplete);
