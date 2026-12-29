using Foundation;
using UIKit;

namespace Art;

[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
{
	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

	/// <summary>
	/// Removes the menus that are made for documents, and the help that doesn't exist.
	/// </summary>
	public override void BuildMenu(IUIMenuBuilder builder)
	{
		base.BuildMenu(builder);
		UIMenuIdentifier[] uselessMenus =
		[
			UIMenuIdentifier.Document, UIMenuIdentifier.Find, UIMenuIdentifier.Spelling, UIMenuIdentifier.Substitutions,
			UIMenuIdentifier.Transformations, UIMenuIdentifier.Speech, UIMenuIdentifier.Format, UIMenuIdentifier.Toolbar,
			UIMenuIdentifier.Sidebar, UIMenuIdentifier.Help
		];
		foreach (var menu in uselessMenus)
			builder.RemoveMenu(menu.GetConstant()!);
	}
}
