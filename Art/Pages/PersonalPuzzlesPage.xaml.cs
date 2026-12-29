using Art.History;

namespace Art.Pages;

/// <summary>
/// Shows the puzzles that don't come from a level, to play them again or rename them.
/// </summary>
public partial class PersonalPuzzlesPage : ContentPage
{
	public PersonalPuzzlesPage()
	{
		InitializeComponent();
		Application.Current!.RequestedThemeChanged += OnThemeChanged;
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		ShowPuzzles();
	}

	void ShowPuzzles() => BindableLayout.SetItemsSource(PuzzleList, App.GameHistory.GetPersonalPuzzles());

	void OnThemeChanged(object? sender, AppThemeChangedEventArgs e) => ShowPuzzles();

	async void OnEnterClicked(object? sender, EventArgs e) => await Navigation.PushAsync(new EntryPage());

	async void OnPuzzleTapped(object? sender, TappedEventArgs e) =>
		await Navigation.PushAsync(new GamePage(GameOf(sender).ResumeOrRestart()));

	async void OnRenameClicked(object? sender, EventArgs e)
	{
		var game = GameOf(sender);
		if (await PuzzleNaming.AskNameAsync(this, "Renommer", game.Name) is not string name)
			return;

		App.GameHistory.Rename(game.Puzzle, name);
		ShowPuzzles();
	}

	async void OnShareClicked(object? sender, EventArgs e) => await PuzzleSharing.ShareAsync(this, GameOf(sender));

	static Game GameOf(object? sender) => ((PersonalPuzzle)((View)sender!).BindingContext).LastGame;
}
