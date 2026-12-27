using Art.Drawing;
using Art.History;

namespace Art.Pages;

/// <summary>
/// Shows the days when the player has played, and the games of the selected day.
/// </summary>
public partial class HistoryPage : ContentPage
{
	readonly GameHistory history = App.GameHistory;
	readonly HistoryDrawable chart = new();

	public HistoryPage()
	{
		InitializeComponent();
		chart.SelectedDay = history.Today;
		Chart.Drawable = chart;
		Application.Current!.RequestedThemeChanged += OnThemeChanged;
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		ShowChart();
		ShowStreak();
		ShowGames();
		ShowSignature();
	}

	void ShowChart()
	{
		chart.Today = history.Today;
		chart.GameCounts = history.CountGamesByDay();
		BindableLayout.SetItemsSource(Legend, HistoryDrawable.DayColors);
		Chart.Invalidate();
	}

	void OnThemeChanged(object? sender, AppThemeChangedEventArgs e) => ShowChart();

	void ShowStreak() =>
		StreakLabel.Text = history.GetStreak() switch
		{
			0 => "Jouez aujourd'hui pour commencer une série",
			1 => "Série en cours : 1 jour",
			var streak => $"Série en cours : {streak} jours d'affilée"
		};

	void ShowGames()
	{
		var games = history.PlayedOn(chart.SelectedDay);

		// The list is emptied first: otherwise, it would keep showing the old status of a game that has just been completed.
		BindableLayout.SetItemsSource(GameList, null);
		BindableLayout.SetItemsSource(GameList, games);

		var day = chart.SelectedDay.ToString("dddd d MMMM yyyy", AppCulture.French);
		DayLabel.Text = games.Length switch
		{
			0 => $"Aucune partie le {day}",
			1 => $"1 partie le {day}",
			_ => $"{games.Length} parties le {day}"
		};
	}

	void ShowSignature()
	{
		SignatureLabel.IsVisible = PuzzleSharing.PlayerName != "";
		SignatureLabel.Text = $"Vos partages sont signés « {PuzzleSharing.PlayerName} » · Modifier";
	}

	void OnChartTapped(object? sender, TappedEventArgs e)
	{
		if (chart.DayAt(e.GetPosition(Chart)!.Value, Chart.Width) is not DateOnly day)
			return;

		chart.SelectedDay = day;
		Chart.Invalidate();
		ShowGames();
	}

	async void OnGameTapped(object? sender, TappedEventArgs e)
	{
		var game = (Game)((View)sender!).BindingContext;
		await Navigation.PushAsync(new GamePage(game.ResumeOrRestart()));
	}

	async void OnShareClicked(object? sender, EventArgs e)
	{
		await PuzzleSharing.ShareAsync(this, (Game)((View)sender!).BindingContext);
		ShowSignature();
	}

	async void OnSignatureTapped(object? sender, TappedEventArgs e)
	{
		await PuzzleSharing.AskPlayerNameAsync(this);
		ShowSignature();
	}

	void OnChartSizeChanged(object? sender, EventArgs e)
	{
		// The days are big enough to be touched on a phone, where the year has to be scrolled.
		var daySize = DeviceInfo.Idiom == DeviceIdiom.Phone ? 24 : Math.Clamp(ChartScroll.Width / HistoryDrawable.WeekCount, 14, 28);
		Chart.WidthRequest = daySize * HistoryDrawable.WeekCount;
		Chart.HeightRequest = HistoryDrawable.HeaderHeight + daySize * HistoryDrawable.DaysPerWeek;
		Dispatcher.Dispatch(async () => await ChartScroll.ScrollToAsync(Chart, ScrollToPosition.End, animated: false));
	}
}
