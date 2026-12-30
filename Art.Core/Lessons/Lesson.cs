using Art.Generation;
using Art.Models;

namespace Art.Lessons;

/// <summary>
/// A lesson on a grid already started, where the player makes some gestures one after the other.
/// </summary>
/// <param name="Steps">The gestures of a player who chooses the digit first.</param>
/// <param name="CellFirstSteps">The gestures of a player who chooses the cell first.</param>
/// <param name="Conclusion">The message shown at the end.</param>
/// <param name="NextLevel">The level where the player can practice.</param>
public record Lesson(
	string Name, string Description, string Puzzle, string Digits, string Candidates,
	LessonStep[] Steps, LessonStep[] CellFirstSteps, string Conclusion, Difficulty NextLevel)
{
	public static Lesson Gestures { get; } = new(
		"Les gestes",
		"Choisir, poser et noter un chiffre",
		"910005300300187400040600005030840006094306780500012030600004010008971003003500049",
		"910025300365187492840603175031849526294306781586012934609234017408971653173568249",
		"",
		[
			new(LessonGesture.SelectDigit, "Bonjour ! Pour poser un chiffre, choisissez-le d'abord. Touchez le 5.", 5),
			new(LessonGesture.PlaceDigit, "Touchez deux fois la case qui clignote : le 5 sera posé.", 5, new Position(4, 4)),
			new(LessonGesture.ToggleCandidate, "Bravo ! Un doute ? Touchez une seule fois la case qui clignote.", 5, new Position(6, 1)),
			new(LessonGesture.AskForHint, "Le 5 est noté en petit. Vous êtes bloqué ? Touchez l'ampoule.")
		],
		[
			new(LessonGesture.SelectCell, "Bonjour ! Pour remplir une case, choisissez-la d'abord. Touchez celle qui clignote.", Cell: new Position(4, 4)),
			new(LessonGesture.EnterDigit, "Sa ligne, sa colonne et son bloc s'éclairent : il n'y manque que le 5. Touchez le 5.", 5, new Position(4, 4)),
			new(LessonGesture.SelectCell, "Bravo ! Un doute ? Touchez l'autre case qui clignote.", Cell: new Position(6, 1)),
			new(LessonGesture.TakeNotes, "Pour noter un chiffre sans le poser, touchez le crayon."),
			new(LessonGesture.EnterDigit, "Les chiffres du clavier rapetissent : ils seront notés. Touchez le 5.", 5, new Position(6, 1)),
			new(LessonGesture.AskForHint, "Le 5 est noté en petit. Vous êtes bloqué ? Touchez l'ampoule.")
		],
		"L'ampoule vous montrera une technique, et vous l'expliquera.",
		Difficulty.Easy);

	public static Lesson Chains { get; } = new(
		"Les chaînes",
		"Relier des candidats pour en éliminer",
		"050340000400007000080000200007580003020406010800071500001000040000200007000015020",
		"052348070403627850786159234007582493529436718834971562271803045305204187048715320",
		"19,,,,,,69,,169,,19,,,,,,,19,,,,,,,,,,16,16,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,69,,69,,,,69,,,69,,,,,69,,,,,,,,69",
		[
			new(LessonGesture.StartChain, "Une chaîne relie les places d'un chiffre. Gardez le doigt sur la case qui clignote.", 9, new Position(6, 6)),
			new(LessonGesture.ContinueChain, "Dans cette colonne, le 9 n'a que deux places. Touchez l'autre.", 9, new Position(0, 6)),
			new(LessonGesture.ContinueChain, "Trait plein : l'un des deux est forcément vrai. Continuez sur cette ligne.", 9, new Position(0, 0)),
			new(LessonGesture.ContinueChain, "Pointillé : les deux ne peuvent pas être vrais. Terminez dans cette colonne.", 9, new Position(8, 0)),
			new(LessonGesture.ToggleCandidate, "Un des deux bouts est donc vrai. Cette case voit les deux : touchez-la pour retirer son 9.", 9, new Position(8, 8))
		],
		[
			new(LessonGesture.StartChain, "Une chaîne relie les places d'un chiffre. Gardez le doigt sur la case qui clignote.", 9, new Position(6, 6)),
			new(LessonGesture.ContinueChain, "Dans cette colonne, le 9 n'a que deux places. Touchez l'autre.", 9, new Position(0, 6)),
			new(LessonGesture.ContinueChain, "Trait plein : l'un des deux est forcément vrai. Continuez sur cette ligne.", 9, new Position(0, 0)),
			new(LessonGesture.ContinueChain, "Pointillé : les deux ne peuvent pas être vrais. Terminez dans cette colonne.", 9, new Position(8, 0)),
			new(LessonGesture.SelectCell, "Un des deux bouts est donc vrai. Cette case voit les deux : touchez-la.", Cell: new Position(8, 8)),
			new(LessonGesture.TakeNotes, "Son 9 est impossible. Touchez le crayon pour changer ses notes."),
			new(LessonGesture.EnterDigit, "Touchez le 9 pour le retirer.", 9, new Position(8, 8))
		],
		"Voilà à quoi sert une chaîne : éliminer un candidat avec certitude !",
		Difficulty.Extreme);

	public static Lesson[] All { get; } = [Gestures, Chains];
}
