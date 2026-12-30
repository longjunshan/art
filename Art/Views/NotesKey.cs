using Art.Drawing;

namespace Art.Views;

/// <summary>
/// The pencil of the keypad, for a player who chooses the cell first: while it is active, the digits are written as candidates.
/// </summary>
public class NotesKey : Border
{
	readonly Image icon = new();

	public event EventHandler? Tapped;

	public bool IsActive
	{
		get;
		set
		{
			field = value;
			SetDynamicResource(BackgroundColorProperty, value ? nameof(Palette.PrimaryDark) : nameof(Palette.PrimaryLight));
			icon.SetAppTheme<ImageSource>(Image.SourceProperty, value ? "pencil_dark.png" : "pencil.png", "pencil_dark.png");
		}
	}

	public NotesKey()
	{
		var resources = Application.Current!.Resources;
		Style = (Style)resources["ActionKey"];
		icon.Style = (Style)resources["ActionIcon"];
		Content = icon;
		IsActive = false;
		ToolTipProperties.SetText(this, "Noter des candidats");
		SemanticProperties.SetDescription(this, "Notes");

		var tap = new TapGestureRecognizer();
		tap.Tapped += (_, _) => Tapped?.Invoke(this, EventArgs.Empty);
		GestureRecognizers.Add(tap);
	}
}
