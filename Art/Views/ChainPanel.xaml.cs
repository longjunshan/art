using Art.Models;
using Art.Solving;

namespace Art.Views;

/// <summary>
/// Lets the player draw a chain on the grid, and explains its last link.
/// </summary>
public partial class ChainPanel : ContentView
{
	const string Instructions = "Touchez une case éclairée pour continuer, ou la même case pour changer de chiffre.";

	SudokuGrid grid = new();
	ChainNote chain = new(new SudokuGrid());

	public event EventHandler? Closed;

	public ChainPanel() => InitializeComponent();

	public void Open(SudokuGrid grid, ChainNote chain)
	{
		(this.grid, this.chain) = (grid, chain);
		IsVisible = true;
		ShowLastLink();
	}

	public void ContinueTo(Position cell)
	{
		if (chain.ContinueTo(cell))
			ShowLastLink();
		else
			MessageLabel.Text = Instructions;
	}

	void ShowLastLink()
	{
		if (chain.Candidates is not [.., var previous, var last])
		{
			MessageLabel.Text = Instructions;
			return;
		}

		var link = previous.Position == last.Position
			? $"Dans {last.Position}, du {previous.Digit} au {last.Digit}"
			: $"Le {last.Digit}, de {previous.Position} à {last.Position}";
		MessageLabel.Text = Links.AreStronglyLinked(grid, previous, last)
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
			ShowLastLink();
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
