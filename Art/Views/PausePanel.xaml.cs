namespace Art.Views;

/// <summary>
/// Replaces the keypad while the game is on pause.
/// </summary>
public partial class PausePanel : ContentView
{
	public event EventHandler? ResumeRequested;

	public PausePanel() => InitializeComponent();

	public void Open(string playTime)
	{
		PlayTimeLabel.Text = playTime;
		IsVisible = true;
	}

	void OnResumeClicked(object? sender, EventArgs e) => ResumeRequested?.Invoke(this, e);
}
