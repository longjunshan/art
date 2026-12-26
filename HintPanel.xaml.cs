using Art.Models;
using Art.Solving;

namespace Art;

/// <summary>
/// Lists the steps that move the puzzle forward, then explains the one chosen by the player.
/// </summary>
public partial class HintPanel : ContentView
{
	SudokuGrid grid = new();
	Step[] steps = [];

	/// <summary>
	/// The step to draw on the grid, if any.
	/// </summary>
	public Step? CurrentStep { get; private set; }

	/// <summary>
	/// Raised when the grid, the current step or the visibility of the panel has changed.
	/// </summary>
	public event EventHandler? Changed;

	public HintPanel() => InitializeComponent();

	public void Open(SudokuGrid grid)
	{
		this.grid = grid;
		IsVisible = true;
		FindSteps();
	}

	void FindSteps()
	{
		steps = Solver.FindSteps(grid);
		StepList.ItemsSource = steps;

		// A mistake must be fixed before anything else, so it is shown without going through the list.
		Show(steps is [{ CellsToRefill.Length: > 0 } correction] ? correction : null);
	}

	void Show(Step? step)
	{
		CurrentStep = step;
		StepList.SelectedItem = null;
		StepList.IsVisible = step is null && steps.Length > 0;
		StepDetail.IsVisible = !StepList.IsVisible;
		ApplyButton.IsVisible = step is not null;
		BackButton.Text = step is null || steps.Length == 1 ? "Fermer" : "Retour";
		TitleLabel.Text = step?.Technique ?? "Astuces";
		ExplanationLabel.Text = step?.Explanation
			?? (grid.IsSolved ? "Bravo, la grille est terminée !" : "Aucune technique connue ne fait avancer cette grille.");
		if (step?.Chain.Length > 0)
			ExplanationLabel.Text += "\n\nTrait plein : si l'un est faux, l'autre est vrai.\nPointillé : les deux ne peuvent pas être vrais.";
		Changed?.Invoke(this, EventArgs.Empty);
	}

	void OnStepSelected(object? sender, SelectionChangedEventArgs e)
	{
		if (e.CurrentSelection is [Step step])
			Show(step);
	}

	void OnBackClicked(object? sender, EventArgs e)
	{
		if (CurrentStep is null || steps.Length == 1)
			IsVisible = false;
		Show(null);
	}

	void OnApplyClicked(object? sender, EventArgs e)
	{
		grid.Apply(CurrentStep!);
		FindSteps();
	}
}
