using Art.History;
using Art.Lessons;
using Art.Solving;

namespace Art.Pages;

public partial class HomePage : ContentPage
{
	public HomePage() => InitializeComponent();

	protected override void OnAppearing()
	{
		base.OnAppearing();
		Pet.Start();
		Invitation.IsVisible = App.GameHistory.Games.Count == 0;
	}

	protected override void OnDisappearing()
	{
		base.OnDisappearing();
		Pet.Stop();
	}

	async void OnNewGameClicked(object? sender, EventArgs e) => await Navigation.PushAsync(new NewGamePage());

	async void OnChallengeClicked(object? sender, EventArgs e)
	{
		// The player can refuse the access to the clipboard, or not have copied the message yet.
		var sharedPuzzle = SharedPuzzle.Parse(await Clipboard.Default.GetTextAsync());
		if (sharedPuzzle is null)
		{
			var message = await DisplayPromptAsync("Défi reçu", "Collez ici le message reçu, en entier.", "OK", "Annuler");
			if (message is null)
				return;
			sharedPuzzle = SharedPuzzle.Parse(message);
		}

		if (sharedPuzzle is null)
			await DisplayAlertAsync("Aucune grille trouvée", "Le message doit contenir les 81 chiffres de la grille.", "OK");
		else
			await OpenAsync(sharedPuzzle);
	}

	async void OnHistoryClicked(object? sender, EventArgs e) => await Navigation.PushAsync(new HistoryPage());

	async void OnInvitationTapped(object? sender, TappedEventArgs e) => await Navigation.PushAsync(new LessonPage(Lesson.Gestures));

	async void OnLessonsClicked(object? sender, EventArgs e) => await Navigation.PushAsync(new LessonListPage());

	async void OnPrivacyClicked(object? sender, EventArgs e) =>
		await Launcher.Default.OpenAsync("https://github.com/longjunshan/art/blob/main/PRIVACY_POLICY.md");

	async Task OpenAsync(SharedPuzzle sharedPuzzle)
	{
		if (await PuzzleChecker.FindProblemAsync(sharedPuzzle.Puzzle) is string problem)
		{
			await DisplayAlertAsync("Grille à vérifier", problem, "OK");
			return;
		}

		var history = App.GameHistory;
		var game = history.FindFirstGame(sharedPuzzle.Puzzle) ?? Game.Create(sharedPuzzle.Name, sharedPuzzle.Puzzle);
		var isFromSomeoneElse = sharedPuzzle.Result?.PlayerName != PuzzleSharing.PlayerName;
		if (sharedPuzzle.Result is not null && isFromSomeoneElse)
		{
			game.Opponent = sharedPuzzle.Result;
			history.SaveIfStarted(game);
		}

		if (game.IsCompleted)
			await DisplayAlertAsync($"Vous avez terminé « {game.Name} »", $"Vous : {game.ResultText}\n{game.OpponentText}", "OK");
		else
			await OfferToPlayAsync(game);
	}

	async Task OfferToPlayAsync(Game game)
	{
		var challenge = game.HasOpponent ? $"{game.OpponentText}\nFerez-vous mieux ?" : "Aucun score à battre pour l'instant.";
		if (!await DisplayAlertAsync($"Grille « {game.Name} »", challenge, "Jouer", "Annuler"))
			return;

		// The game is saved even before the first move, so that the player doesn't have to find the message again.
		App.GameHistory.Save(game);
		await Navigation.PushAsync(new GamePage(game));
	}
}
