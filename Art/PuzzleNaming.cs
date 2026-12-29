using Art.Generation;

namespace Art;

/// <summary>
/// Asks the player to name the puzzles that don't come from a level.
/// </summary>
static class PuzzleNaming
{
	const string DefaultName = "Grille saisie";

	/// <summary>
	/// Returns null if the player cancels or chooses the name of a level.
	/// </summary>
	public static async Task<string?> AskNameAsync(Page page, string acceptText, string currentName = "")
	{
		var name = await page.DisplayPromptAsync(
			"Nom de la grille", "Il permet de la retrouver dans « Mes grilles ».", acceptText, "Annuler", DefaultName, maxLength: 30, initialValue: currentName);
		if (string.IsNullOrWhiteSpace(name))
			return name is null ? null : DefaultName;

		name = name.Trim();
		if (Difficulty.Find(name) is null)
			return name;

		await page.DisplayAlertAsync("Nom à changer", $"« {name} » est le nom d'un niveau. Choisissez-en un autre.", "OK");
		return null;
	}
}
