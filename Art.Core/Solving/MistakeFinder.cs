using Art.Models;

namespace Art.Solving;

/// <summary>
/// Finds what the player must fix first, because the techniques rely on complete and right candidates.
/// </summary>
static class MistakeFinder
{
	public static Step? FindCorrection(SudokuGrid grid) =>
		FindWrongDigits(grid)
		?? FindCellsWithoutCandidates(grid)
		?? FindMissingCandidates(grid)
		?? FindImpossibleCandidates(grid);

	static Step? FindWrongDigits(SudokuGrid grid) =>
		CreateRefill(
			"Erreur de saisie",
			"Un ou plusieurs chiffres saisis ne mènent pas à la solution. On peut vider ces cases.",
			Position.All.Where(cell => grid[cell].Value is int value && value != grid.SolutionAt(cell)));

	static Step? FindCellsWithoutCandidates(SudokuGrid grid) =>
		CreateRefill(
			"Candidats à compléter",
			"Les astuces s'appuient sur les candidats. On peut remplir ceux des cases qui n'en ont pas.",
			EmptyCells(grid).Where(cell => grid[cell].Candidates.Count == 0));

	static Step? FindMissingCandidates(SudokuGrid grid) =>
		CreateRefill(
			"Candidat manquant",
			"Un candidat nécessaire a été retiré de ces cases. On peut remettre tous leurs candidats possibles.",
			EmptyCells(grid).Where(cell => !grid[cell].Candidates.Contains(grid.SolutionAt(cell))));

	static Step? FindImpossibleCandidates(SudokuGrid grid)
	{
		var impossibleCandidates = grid.CandidatesIn(EmptyCells(grid))
			.Where(candidate => grid.IsUsedByPeer(candidate.Position, candidate.Digit))
			.ToArray();
		if (impossibleCandidates.Length == 0)
			return null;

		return new Step(
			"Candidats impossibles",
			"Ces candidats sont déjà placés sur la même ligne, la même colonne ou dans le même bloc. On peut les retirer.")
		{
			Eliminations = impossibleCandidates
		};
	}

	static IEnumerable<Position> EmptyCells(SudokuGrid grid) => Position.All.Where(cell => grid[cell].IsEmpty);

	static Step? CreateRefill(string technique, string explanation, IEnumerable<Position> cells)
	{
		Position[] cellsToRefill = [.. cells];
		return cellsToRefill.Length == 0
			? null
			: new Step(technique, explanation) { CellsToRefill = cellsToRefill, Cells = cellsToRefill };
	}
}
