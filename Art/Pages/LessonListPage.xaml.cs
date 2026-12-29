using Art.Lessons;

namespace Art.Pages;

public partial class LessonListPage : ContentPage
{
	public LessonListPage() => InitializeComponent();

	async void OnLessonTapped(object? sender, TappedEventArgs e) =>
		await this.ReplaceWithAsync(new LessonPage((Lesson)((Border)sender!).BindingContext));
}
