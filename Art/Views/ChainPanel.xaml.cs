using Art.Models;
using Art.Solving;

namespace Art.Views;

/// <summary>
/// Lets the player draw a chain on the grid, and explains its last link.
/// </summary>
public partial class ChainPanel : ContentView
{
	const string Instructions = "Touchez une case éclairée pour continuer, ou la même case pour relier un autre de ses chiffres.";

	/// <summary>
	/// The width of the digits is shared out as if there were at least five of them, so that they don't get too wide.
	/// </summary>
	const int MinDigitColumns = 5;

	SudokuGrid grid = new();
	ChainNote chain = new(new SudokuGrid());

	public event EventHandler? Closed;

	public ChainPanel() => InitializeComponent();

	/// <summary>
	/// Whether the player can correct or close the chain.
	/// </summary>
	public bool HasButtons
	{
		get => Buttons.IsVisible;
		set => Buttons.IsVisible = value;
	}

	public void Open(SudokuGrid grid, ChainNote chain)
	{
		(this.grid, this.chain) = (grid, chain);
		IsVisible = true;
		Refresh();
	}

	public void ContinueTo(Position cell)
	{
		if (chain.ContinueTo(cell))
			Refresh();
		else
			MessageLabel.Text = Instructions;
	}

	void Refresh()
	{
		var isStarting = chain.Candidates.Count == 1;
		TitleLabel.Text = isStarting ? "Chiffre de départ" : "Votre chaîne";
		MessageLabel.Text = isStarting ? Instructions : ExplainLink(chain.Candidates[^2], chain.Candidates[^1]);

		DigitPicker.IsVisible = isStarting;
		if (isStarting)
			ShowDigits();
	}

	/// <summary>
	/// Shows the digits of the first cell, to let the player start with another one.
	/// </summary>
	void ShowDigits()
	{
		var start = chain.Candidates[0];
		Candidate[] candidates = [.. grid.CandidatesIn([start.Position]).OrderBy(candidate => candidate.Digit)];

		DigitPicker.Children.Clear();
		DigitPicker.ColumnDefinitions.Clear();
		for (var i = 0; i < Math.Max(MinDigitColumns, candidates.Length); i++)
			DigitPicker.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));

		foreach (var (column, candidate) in candidates.Index())
		{
			var button = new Button
			{
				Text = candidate.Digit.ToString(),
				Style = (Style)Application.Current!.Resources[candidate == start ? "PanelPrimaryButton" : "PanelSecondaryButton"],
				Padding = 0
			};
			button.Clicked += (_, _) =>
			{
				chain.Start(candidate);
				Refresh();
			};
			DigitPicker.Add(button, column);
		}
	}

	string ExplainLink(Candidate previous, Candidate last)
	{
		var link = previous.Position == last.Position
			? $"Dans {last.Position}, du {previous.Digit} au {last.Digit}"
			: $"Le {last.Digit}, de {previous.Position} à {last.Position}";
		return Links.AreStronglyLinked(grid, previous, last)
			? $"{link} : lien fort.\nSi l'un est faux, l'autre est vrai."
			: $"{link} : lien faible.\nLes deux ne peuvent pas être vrais.";
	}

	void Close()
	{
		IsVisible = false;
		Closed?.Invoke(this, EventArgs.Empty);
	}

	void OnRemoveClicked(object? sender, EventArgs e)
	{
		chain.RemoveLast();
		if (chain.Candidates.Count > 0)
			Refresh();
		else
			Close();
	}

	void OnClearClicked(object? sender, EventArgs e)
	{
		chain.Clear();
		Close();
	}

	void OnDoneClicked(object? sender, EventArgs e) => Close();
}
