namespace Art.Pages;

static class NavigationExtensions
{
	/// <summary>
	/// Opens a page instead of this one, so that the back button returns to the previous page.
	/// </summary>
	/// <remarks>
	/// Only one page is removed at a time: on iOS, the screen would be empty after going back if there were two.
	/// </remarks>
	public static async Task ReplaceWithAsync(this Page page, Page nextPage)
	{
		await page.Navigation.PushAsync(nextPage);
		page.Navigation.RemovePage(page);
	}
}
