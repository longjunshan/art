using Art.History;
using Art.Lessons;
using Art.Models;
using Art.Solving;
using Art.Views;

namespace Art.Pages;

/// <summary>
/// Teaches something on a real grid, guided by the pet.
/// </summary>
public partial class LessonPage : ContentPage
{
	readonly Lesson lesson;
	readonly LessonStep[] steps;
	readonly SudokuGrid grid;
	readonly ChainNote chain;
	readonly IDispatcherTimer targetTimer;
	int stepIndex;

	public LessonPage(Lesson lesson)
	{
		InitializeComponent();
		this.lesson = lesson;
		steps = Settings.IsCellFirst ? lesson.CellFirstSteps : lesson.Steps;
		Title = TitleLabel.Text = lesson.Name;
		StartButton.Text = $"Commencer une grille {lesson.NextLevel.Name}";

		// The pencil is only useful to a player who chooses the cell first.
		if (!Settings.IsCellFirst)
		{
			ActionKeys.Remove(NotesKey);
			ActionKeys.ColumnDefinitions.RemoveAt(3);
		}

		grid = new SudokuGrid(lesson.Puzzle);
		grid.Restore(lesson.Digits, lesson.Candidates);
		chain = new ChainNote(grid);
		Board.Show(grid, chain);

		// What the player has to touch is animated in the meantime.
		targetTimer = Dispatcher.CreateTimer();
		targetTimer.Interval = TimeSpan.FromMilliseconds(1200);
		targetTimer.Tick += (_, _) => AnimateTarget();
		ShowStep();
	}

	/// <summary>
	/// What the player has to do, or null at the end.
	/// </summary>
	LessonStep? Step => stepIndex < steps.Length ? steps[stepIndex] : null;

	protected override void OnAppearing()
	{
		base.OnAppearing();
		Pet.Start();
		targetTimer.Start();
	}

	protected override void OnDisappearing()
	{
		base.OnDisappearing();
		Pet.Stop();
		targetTimer.Stop();
		LoadingView.Cancel();
	}

	void Continue()
	{
		stepIndex++;
		Pet.Show(Step is null ? PetMood.Partying : PetMood.Proud);
		ShowStep();
	}

	void ShowStep()
	{
		MessageLabel.Text = Step?.Message ?? lesson.Conclusion;
		if (Step is { Digit: > 0, Gesture: not LessonGesture.SelectDigit })
			Board.SelectedDigit = Step.Digit;
		Keypad.Update(grid, Settings.IsCellFirst ? null : Board.SelectedDigit);

		ChainPanel.IsVisible = Board.IsEditingChain = Step?.Gesture == LessonGesture.ContinueChain;
		EndPanel.IsVisible = Step is null;
		SkipButton.IsVisible = Step is not null;
		Keypad.IsVisible = !ChainPanel.IsVisible && !EndPanel.IsVisible;
	}

	void AnimateTarget()
	{
		if (Step?.Gesture is LessonGesture.SelectDigit or LessonGesture.EnterDigit)
			Pulse(Keypad.KeyOf(Step.Digit));
		else if (Step?.Gesture == LessonGesture.TakeNotes)
			Pulse(NotesKey);
		else if (Step?.Gesture == LessonGesture.AskForHint)
			Pulse(HintKey);
		else if (Step is not null)
			_ = Board.PlayWavesAsync(Step.Cell, [Step.Cell], waveCount: 1);
	}

	static async void Pulse(View view)
	{
		await view.ScaleToAsync(0.85, 200, Easing.CubicOut);
		await view.ScaleToAsync(1, 300, Easing.CubicOut);
	}

	void OnDigitTapped(object? sender, int digit)
	{
		if (Step is not { Gesture: LessonGesture.SelectDigit or LessonGesture.EnterDigit } step)
			return;

		if (digit != step.Digit)
		{
			MessageLabel.Text = $"Presque ! Touchez le {step.Digit}, sur la touche qui bouge.";
			return;
		}

		if (step.Gesture == LessonGesture.EnterDigit && NotesKey.IsActive)
			grid.ToggleCandidate(step.Cell, digit);
		else if (step.Gesture == LessonGesture.EnterDigit)
			grid.ToggleValue(step.Cell, digit);
		Continue();
	}

	void OnNotesTapped(object? sender, EventArgs e)
	{
		if (Step?.Gesture != LessonGesture.TakeNotes)
			return;

		NotesKey.IsActive = Keypad.ShowsNotes = true;
		Continue();
	}

	async void OnCellTapped(object? sender, CellTap tap)
	{
		if (Step is not LessonStep step
			|| step.Gesture is LessonGesture.SelectDigit or LessonGesture.EnterDigit or LessonGesture.TakeNotes or LessonGesture.AskForHint)
			return;

		if (tap.Cell != step.Cell)
		{
			// The second tap of a double tap can come after the end of the previous step.
			if (!tap.IsDoubleTap)
				MessageLabel.Text = "Pas celle-ci : touchez la case qui clignote.";
			return;
		}

		switch (step.Gesture)
		{
			case LessonGesture.SelectCell:
				Board.SelectedCell = step.Cell;
				Continue();
				break;

			case LessonGesture.PlaceDigit when tap.IsDoubleTap:
				grid.ToggleValue(step.Cell, step.Digit);
				Board.SelectedCell = step.Cell;
				Continue();
				break;

			case LessonGesture.PlaceDigit:
				grid.ToggleCandidate(step.Cell, step.Digit);
				await Task.Delay(700);
				if (step == Step)
					MessageLabel.Text = "Presque ! Touchez la case deux fois de suite, plus vite.";
				break;

			case LessonGesture.ToggleCandidate:
				grid.ToggleCandidate(step.Cell, step.Digit);
				Board.SelectedCell = step.Cell;
				Continue();
				break;

			case LessonGesture.StartChain:
				MessageLabel.Text = "Presque ! Gardez le doigt appuyé un peu plus longtemps.";
				break;

			case LessonGesture.ContinueChain:
				ChainPanel.ContinueTo(step.Cell);
				Continue();
				break;
		}
	}

	void OnCandidateHeld(object? sender, Candidate candidate)
	{
		if (Step?.Gesture != LessonGesture.StartChain || candidate.Position != Step.Cell)
			return;

		chain.Start(new Candidate(Step.Cell, Step.Digit));
		ChainPanel.Open(grid, chain);
		Continue();
	}

	void OnHintTapped(object? sender, TappedEventArgs e)
	{
		if (Step?.Gesture == LessonGesture.AskForHint)
			Continue();
	}

	async void OnStartClicked(object? sender, EventArgs e)
	{
		if (await LoadingView.CreateGameAsync(lesson.NextLevel) is Game game)
			await this.ReplaceWithAsync(new GamePage(game));
	}

	async void OnSkipClicked(object? sender, EventArgs e) => await this.CloseAsync();
}
