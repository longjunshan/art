using System.Diagnostics;
using Art.Models;
using Art.Solving;

namespace Art.History;

/// <summary>
/// A game being played. It measures the time, saves every change of the grid, and calculates the score at the end.
/// </summary>
public class GameSession
{
	readonly GameHistory history;
	readonly Task<int> puzzleValue;
	readonly TimeSpan earlierPlayTime;
	readonly Stopwatch stopwatch = new();

	public Game Game { get; }

	public SudokuGrid Grid { get; }

	public ChainNote Chain { get; }

	/// <summary>
	/// The score, as soon as the puzzle is completed.
	/// </summary>
	public Score? Score { get; private set; }

	public GameSession(Game game, GameHistory history)
	{
		Game = game;
		this.history = history;
		earlierPlayTime = game.PlayTime;

		Grid = new SudokuGrid(game.Puzzle);
		Grid.Restore(game.Digits, game.Candidates);
		Grid.Changed += SaveProgress;

		Chain = new ChainNote(Grid);
		Chain.Restore(game.Chain);
		Chain.Changed += SaveChain;

		// Solving the puzzle takes some time, so it is done in advance.
		puzzleValue = Task.Run(() => Score.ValueOf(game.Puzzle));
	}

	public void StartClock() => stopwatch.Start();

	public void PauseClock()
	{
		stopwatch.Stop();
		UpdatePlayTime();
		history.SaveIfStarted(Game);
	}

	public void UpdatePlayTime() => Game.PlayTime = earlierPlayTime + stopwatch.Elapsed;

	public void PayForHint(Step step)
	{
		Game.HintCost += step.Cost;
		history.SaveIfStarted(Game);
	}

	void SaveProgress()
	{
		if (Grid.Digits == Game.Digits && Grid.Candidates == Game.Candidates)
			return;

		(Game.Digits, Game.Candidates) = (Grid.Digits, Grid.Candidates);
		if (Grid.IsSolved)
			Complete();
		history.Save(Game);
	}

	void SaveChain()
	{
		Game.Chain = Chain.Text;
		history.SaveIfStarted(Game);
	}

	void Complete()
	{
		stopwatch.Stop();
		UpdatePlayTime();
		Score = Score.Create(puzzleValue.Result, Game.HintCost, Game.PlayTime);
		(Game.IsCompleted, Game.Score) = (true, Score.Total);
	}
}
