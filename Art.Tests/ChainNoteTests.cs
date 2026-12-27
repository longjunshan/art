using Art.Models;
using Art.Solving;

namespace Art.Tests;

public class ChainNoteTests
{
	static readonly Position First = new(4, 4);
	static readonly Position SameColumn = new(6, 4);
	static readonly Position SameRow = new(6, 0);
	static readonly Position Elsewhere = new(0, 8);

	readonly SudokuGrid grid = new();
	readonly ChainNote chain;

	public ChainNoteTests()
	{
		AddCandidates(First, 4, 5);
		AddCandidates(SameColumn, 4, 6);
		AddCandidates(SameRow, 4, 7, 9);
		AddCandidates(Elsewhere, 4, 8);
		chain = new ChainNote(grid);
	}

	[Fact]
	public void ChainFollowsADigitThroughCellsThatSeeEachOther()
	{
		chain.Start(new Candidate(First, 4));

		Assert.False(chain.ContinueTo(Elsewhere));
		Assert.True(chain.ContinueTo(SameColumn));
		Assert.True(chain.ContinueTo(SameRow));
		Assert.Equal([new(First, 4), new(SameColumn, 4), new(SameRow, 4)], chain.Candidates);
	}

	[Fact]
	public void ChainDoesNotGoToACellWithoutTheDigit()
	{
		chain.Start(new Candidate(First, 5));

		Assert.False(chain.ContinueTo(SameColumn));
		Assert.Single(chain.Candidates);
	}

	[Fact]
	public void ChainChangesDigitInsideItsLastCell()
	{
		chain.Start(new Candidate(SameRow, 4));

		int[] LastDigits() => [.. chain.Candidates.Select(candidate => candidate.Digit)];
		chain.ContinueTo(SameRow);
		Assert.Equal([4, 7], LastDigits());
		chain.ContinueTo(SameRow);
		Assert.Equal([4, 9], LastDigits());
		chain.ContinueTo(SameRow);
		Assert.Equal([4], LastDigits());
	}

	[Fact]
	public void ChainOnlyComesBackToItsStart()
	{
		var otherCorner = new Position(4, 0);
		AddCandidates(otherCorner, 4);
		chain.Start(new Candidate(First, 4));
		chain.ContinueTo(SameColumn);

		Assert.False(chain.CanContinueTo(First));
		chain.ContinueTo(SameRow);
		chain.ContinueTo(otherCorner);
		Assert.False(chain.CanContinueTo(SameRow));
		Assert.True(chain.ContinueTo(First));
	}

	[Fact]
	public void ChainIsHiddenWhileACandidateIsMissing()
	{
		chain.Start(new Candidate(First, 4));
		chain.ContinueTo(SameColumn);

		grid.ToggleCandidate(SameColumn, 4);
		Assert.False(chain.IsVisible);
		grid.Undo();
		Assert.True(chain.IsVisible);
	}

	[Fact]
	public void ChainIsRestoredFromItsText()
	{
		chain.Start(new Candidate(First, 5));
		chain.ContinueTo(First);
		chain.ContinueTo(SameColumn);

		var restoredChain = new ChainNote(grid);
		restoredChain.Restore(chain.Text);

		Assert.Equal("445444644", chain.Text);
		Assert.Equal(chain.Candidates, restoredChain.Candidates);
	}

	[Fact]
	public void LinkIsStrongWhenThereAreOnlyTwoCandidates()
	{
		Assert.True(Links.AreStronglyLinked(grid, new(First, 4), new(First, 5)));
		Assert.True(Links.AreStronglyLinked(grid, new(First, 4), new(SameColumn, 4)));
		Assert.False(Links.AreStronglyLinked(grid, new(SameRow, 4), new(SameRow, 7)));

		AddCandidates(new Position(8, 4), 4);
		Assert.False(Links.AreStronglyLinked(grid, new(First, 4), new(SameColumn, 4)));
	}

	void AddCandidates(Position cell, params int[] digits)
	{
		foreach (var digit in digits)
			grid.ToggleCandidate(cell, digit);
	}
}
