using Art.Generation;
using Art.History;

namespace Art;

/// <summary>
/// Shows the days when the player has played, and the games of the selected day.
/// </summary>
public partial class HistoryPage : ContentPage
{
	readonly HistoryDrawable drawable = new();

	public HistoryPage()
	{
		InitializeComponent();
		Chart.Drawable = drawable;
		drawable.SelectedDay = DateOnly.FromDateTime(DateTime.Now);
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		Refresh();
	}

	void Refresh()
	{
		drawable.Today = DateOnly.FromDateTime(DateTime.Now);
		drawable.GameCounts = App.GameHistory.Games.SelectMany(game => game.PlayedDays).CountBy(day => day).ToDictionary();
		Chart.Invalidate();

		StreakLabel.Text = App.GameHistory.GetStreak(drawable.Today) switch
		{
			0 => "Jouez aujourd'hui pour commencer une série",
			1 => "Série en cours : 1 jour",
			var streak => $"Série en cours : {streak} jours d'affilée"
		};

		var games = App.GameHistory.PlayedOn(drawable.SelectedDay);

		// The list is emptied first: otherwise, it would keep showing the old status of a game that has just been completed.
		BindableLayout.SetItemsSource(GameList, null);
		BindableLayout.SetItemsSource(GameList, games);
		var day = drawable.SelectedDay.ToString("dddd d MMMM yyyy", AppCulture.French);
		DayLabel.Text = games.Length switch
		{
			0 => $"Aucune partie le {day}",
			1 => $"1 partie le {day}",
			_ => $"{games.Length} parties le {day}"
		};
	}

	void OnChartTapped(object? sender, TappedEventArgs e)
	{
		if (drawable.DayAt(e.GetPosition(Chart)!.Value, Chart.Width) is not DateOnly day)
			return;

		drawable.SelectedDay = day;
		Refresh();
	}

	async void OnGameTapped(object? sender, TappedEventArgs e)
	{
		var game = (Game)((View)sender!).BindingContext;

		// The criteria of a custom puzzle are not saved, so there is no difficulty for it.
		var difficulty = Difficulty.All.FirstOrDefault(difficulty => difficulty.Name == game.Difficulty);
		await Navigation.PushAsync(new MainPage(game.ResumeOrRestart(), difficulty));
	}

	void OnChartSizeChanged(object? sender, EventArgs e)
	{
		// The days are big enough to be touched on a phone, where the year has to be scrolled.
		var pitch = DeviceInfo.Idiom == DeviceIdiom.Phone ? 24 : Math.Clamp(ChartScroll.Width / HistoryDrawable.WeekCount, 14, 28);
		Chart.WidthRequest = pitch * HistoryDrawable.WeekCount;
		Chart.HeightRequest = HistoryDrawable.HeaderHeight + pitch * 7;
		Dispatcher.Dispatch(async () => await ChartScroll.ScrollToAsync(Chart, ScrollToPosition.End, animated: false));
	}
}
