using System.Diagnostics;
using Art.Drawing;

namespace Art.Views;

/// <summary>
/// A small animal that reacts to the game. The player taps it to change it, or to hide it.
/// </summary>
public class PetView : GraphicsView
{
	const string PreferenceKey = "Pet";

	/// <summary>
	/// The animals to choose from. The last choice is to have none.
	/// </summary>
	static readonly Pet?[] Pets = [Pet.Fox, Pet.Panda, null];

	readonly PetDrawable drawable = new();
	readonly IDispatcherTimer timer;
	readonly Stopwatch moodTime = Stopwatch.StartNew();
	PetMood mood;

	public PetView()
	{
		Drawable = drawable;
		SemanticProperties.SetDescription(this, "Changer d'animal");

		var tap = new TapGestureRecognizer();
		tap.Tapped += (_, _) => ShowNextPet();
		GestureRecognizers.Add(tap);

		timer = Dispatcher.CreateTimer();
		timer.Interval = TimeSpan.FromMilliseconds(100);
		timer.Tick += (_, _) => Animate();
	}

	static int PetIndex
	{
		get => Preferences.Default.Get(PreferenceKey, 0);
		set => Preferences.Default.Set(PreferenceKey, value);
	}

	/// <summary>
	/// Shows the pet when its page appears. The Loaded event can't be used instead, because it is not always raised on Mac.
	/// </summary>
	public void Start()
	{
		// The player may have chosen another pet on another page.
		ShowPet();
		WakeUp();
		timer.Start();
	}

	public void Stop() => timer.Stop();

	public void Show(PetMood mood)
	{
		this.mood = mood;
		moodTime.Restart();
		Animate();
	}

	/// <summary>
	/// Tells the pet that the player is there, without interrupting its reactions.
	/// </summary>
	public void WakeUp()
	{
		if (mood is PetMood.Calm or PetMood.Asleep)
			Show(PetMood.Calm);
	}

	void ShowNextPet()
	{
		PetIndex = (PetIndex + 1) % Pets.Length;
		ShowPet();
	}

	void ShowPet()
	{
		drawable.Pet = Pets[PetIndex];
		Invalidate();
	}

	void Animate()
	{
		if (App.IsInBackground)
			return;

		if (moodTime.Elapsed > DurationOf(mood))
		{
			Show(mood == PetMood.Calm ? PetMood.Asleep : PetMood.Calm);
			return;
		}

		var pose = CreatePose(mood, (int)moodTime.ElapsedMilliseconds);
		if (pose == drawable.Pose)
			return;

		drawable.Pose = pose;
		Invalidate();
	}

	static TimeSpan DurationOf(PetMood mood) => mood switch
	{
		PetMood.Calm => TimeSpan.FromMinutes(1),
		PetMood.Hopping => TimeSpan.FromMilliseconds(500),
		PetMood.Proud => TimeSpan.FromMilliseconds(2000),
		PetMood.Worried => TimeSpan.FromMilliseconds(1600),
		_ => TimeSpan.MaxValue
	};

	static PetPose CreatePose(PetMood mood, int time)
	{
		var jumpHeight = (int)Math.Round(Math.Abs(Math.Sin(time * Math.PI / 500)) * 4);
		var isWagging = time / 200 % 2 == 1;
		var symbolHeight = time / 300 % 3;
		return mood switch
		{
			PetMood.Hopping => new(PetEyes.Open, Height: jumpHeight),
			PetMood.Proud => new(PetEyes.Happy, Height: jumpHeight, IsTailRaised: isWagging, Symbol: PetSymbol.Star, SymbolHeight: symbolHeight),
			PetMood.Worried => new(PetEyes.Worried, Shift: time < 800 ? time / 100 % 2 * 2 - 1 : 0, Symbol: PetSymbol.Exclamation),
			PetMood.Thinking => new(PetEyes.LookingUp, IsTailRaised: time % 3000 < 400, Symbol: PetSymbol.Question),
			PetMood.Asleep => new(PetEyes.Closed, Height: time / 1500 % 2, Symbol: PetSymbol.Sleep, SymbolHeight: time / 1000 % 3),
			PetMood.Partying => new(PetEyes.Happy, Height: jumpHeight, IsTailRaised: isWagging, Symbol: PetSymbol.Heart, SymbolHeight: symbolHeight),
			_ => new(time % 4000 > 3800 ? PetEyes.Closed : PetEyes.Open, IsTailRaised: time % 9000 > 8500)
		};
	}
}
