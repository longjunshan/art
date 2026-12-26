using Art.Generation;
using Art.Solving;

namespace Art;

/// <summary>
/// Lets the player choose the criteria of a puzzle.
/// </summary>
public partial class CustomPage : ContentPage
{
	readonly HashSet<ITechnique> selectedTechniques = [];

	int GivenDigits => (int)Math.Round(DigitsSlider.Value);

	int MinSteps => (int)Math.Round(StepsSlider.Value);

	public CustomPage()
	{
		InitializeComponent();

		// The maximum is set first, because it must always be greater than the minimum.
		(DigitsSlider.Maximum, DigitsSlider.Minimum, DigitsSlider.Value) = (36, Difficulty.MinGivenDigits, 30);
		(StepsSlider.Maximum, StepsSlider.Minimum, StepsSlider.Value) = (10, 1, 1);

		foreach (var technique in Difficulty.CustomTechniques)
			AddButton(technique);
		UpdateLabels();
	}

	void AddButton(ITechnique technique)
	{
		var primaryColor = (Color)Application.Current!.Resources["Primary"];
		var button = new Button
		{
			Text = technique.Name,
			Style = (Style)Application.Current.Resources["ChoiceButton"],
			Margin = new Thickness(0, 0, 8, 8)
		};
		button.Clicked += (_, _) =>
		{
			var isSelected = selectedTechniques.Add(technique) || !selectedTechniques.Remove(technique);
			(button.TextColor, button.BackgroundColor) = isSelected ? (Colors.White, primaryColor) : (primaryColor, Color.FromArgb("#EFEFEF"));
			CreateButton.IsEnabled = selectedTechniques.Count > 0;
		};
		TechniqueButtons.Add(button);
	}

	void OnSettingsChanged(object? sender, ValueChangedEventArgs e) => UpdateLabels();

	void UpdateLabels()
	{
		DigitsLabel.Text = $"Chiffres au départ : {GivenDigits}";
		StepsLabel.Text = $"Étapes avec ces techniques : {MinSteps} au minimum";
	}

	async void OnCreateClicked(object? sender, EventArgs e)
	{
		// The order matters: the easiest techniques must be tried first.
		var techniques = Difficulty.CustomTechniques.Where(selectedTechniques.Contains).ToArray();
		await LoadingView.StartGame(Difficulty.CreateCustom(GivenDigits, techniques, MinSteps));
	}

	protected override void OnDisappearing()
	{
		base.OnDisappearing();
		LoadingView.Cancel();
	}
}
