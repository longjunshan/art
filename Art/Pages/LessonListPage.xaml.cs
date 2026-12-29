using Art.Lessons;

namespace Art.Pages;

public partial class LessonListPage : ContentPage
{
	public LessonListPage() => InitializeComponent();

	async void OnLessonTapped(object? sender, TappedEventArgs e)
	{
		// The lesson replaces this page, so that the back button returns to the home page.
		await Navigation.PushAsync(new LessonPage((Lesson)((Border)sender!).BindingContext));
		Navigation.RemovePage(this);
	}
}
