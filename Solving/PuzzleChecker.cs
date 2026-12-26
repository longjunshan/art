using Art.Models;

namespace Art.Solving;

/// <summary>
/// Checks the puzzles entered by the player.
/// </summary>
public static class PuzzleChecker
{
	/// <summary>
	/// Returns what prevents a puzzle from being played, or null if it has a unique solution.
	/// Some impossible puzzles take very long to check, so the search stops after the given time.
	/// </summary>
	public static string? FindProblem(string values, TimeSpan timeout)
	{
		var grid = new SudokuGrid();
		grid.Restore(values, "");
		if (Unit.Rows.SelectMany(row => row.Cells).Any(cell => grid.HasConflict(cell.Row, cell.Column)))
			return "Un chiffre est en double dans une ligne, une colonne ou un bloc.";
		if (!values.Contains('0'))
			return "La grille est déjà remplie. Laissez vides les cases à trouver.";

		using var cancellation = new CancellationTokenSource(timeout);
		try
		{
			return BruteForce.CountSolutions(values, limit: 2, cancellation.Token) switch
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
