using Art.Models;

namespace Art.Solving;

/// <summary>
/// Checks the puzzles entered by the player.
/// </summary>
public static class PuzzleChecker
{
	static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(5);

	/// <summary>
	/// Checks a puzzle in the background. It is nearly always immediate.
	/// </summary>
	public static Task<string?> FindProblemAsync(string puzzle) => Task.Run(() => FindProblem(puzzle, DefaultTimeout));

	/// <summary>
	/// Returns what prevents a puzzle from being played, or null if it has a unique solution.
	/// Some impossible puzzles take very long to check, so the search stops after the given time.
	/// </summary>
	public static string? FindProblem(string puzzle, TimeSpan timeout)
	{
		var grid = new SudokuGrid();
		grid.Restore(puzzle, candidates: "");
		if (Position.All.Any(grid.HasConflict))
			return "Un chiffre est en double dans une ligne, une colonne ou un bloc.";
		if (!puzzle.Contains('0'))
			return "La grille est déjà remplie. Laissez vides les cases à trouver.";

		using var cancellation = new CancellationTokenSource(timeout);
		try
		{
			return BruteForce.CountSolutions(puzzle, limit: 2, cancellation.Token) switch
			{
				0 => "Cette grille n'a aucune solution. Un chiffre est sans doute mal placé.",
				1 => null,
				_ => "Cette grille a plusieurs solutions. Il manque sans doute un chiffre de départ."
			};
		}
		catch (OperationCanceledException)
		{
			return "Cette grille n'a pas pu être vérifiée. Relisez les chiffres saisis.";
		}
	}
}
