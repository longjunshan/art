namespace Art.History;

/// <summary>
/// A puzzle that doesn't come from a level, with the last game played on it.
/// </summary>
public record PersonalPuzzle(Game LastGame, DateOnly AddedDay)
{
	public string AddedText => $"Ajoutée le {AddedDay.ToString("d", AppCulture.French)}";
}
