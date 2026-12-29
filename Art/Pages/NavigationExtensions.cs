namespace Art.Pages;

static class NavigationExtensions
{
	/// <summary>
	/// Opens a page above this one.
	/// </summary>
	public static async Task OpenPageAsync(this Page page, Page nextPage)
	{
		if (page.IsCurrent())
			await page.Navigation.PushAsync(nextPage);
	}

	/// <summary>
	/// Opens a page instead of this one, so that the back button returns to the previous page.
	/// </summary>
	/// <remarks>
	/// Only one page is removed at a time: on iOS, the screen would be empty after going back if there were two.
	/// </remarks>
	public static async Task ReplaceWithAsync(this Page page, Page nextPage)
	{
		if (!page.IsCurrent())
			return;

		await page.Navigation.PushAsync(nextPage);
		page.Navigation.RemovePage(page);
	}

	/// <summary>
	/// Goes back to the previous page.
	/// </summary>
	public static async Task CloseAsync(this Page page)
	{
		if (page.IsCurrent())
			await page.Navigation.PopAsync();
	}

	/// <summary>
	/// Whether the page is still the one shown to the player. When they tap twice, the second tap comes too late.
	/// </summary>
	static bool IsCurrent(this Page page) => Shell.Current.CurrentPage == page;
}
