using System.Diagnostics;
using Art.Drawing;

namespace Art.Views;

/// <summary>
/// The background of a key that can be tapped or held. It fills with red while it is held,
/// to warn the player that something is about to happen, and releasing it earlier cancels the action.
/// </summary>
public class HoldKey : GraphicsView, IDrawable
{
	/// <summary>
	/// A shorter press is a tap.
	/// </summary>
	static readonly TimeSpan TapDuration = TimeSpan.FromMilliseconds(300);

	static readonly TimeSpan HoldDuration = TimeSpan.FromMilliseconds(1100);

	readonly Stopwatch stopwatch = new();
	readonly IDispatcherTimer timer;

	/// <summary>
	/// Whether something happens when the key is held. Otherwise, every press is a tap.
	/// </summary>
	public bool CanBeHeld { get; set; }

	public event EventHandler? Tapped;

	public event EventHandler? Held;

	public HoldKey()
	{
		Drawable = this;

		// The animations of MAUI are not used, because they end at once when the player has disabled them on the phone.
		timer = Dispatcher.CreateTimer();
		timer.Interval = TimeSpan.FromMilliseconds(16);
		timer.Tick += (_, _) => OnTick();

		StartInteraction += (_, _) => Press();
		CancelInteraction += (_, _) => Release();
		DragInteraction += (_, e) =>
		{
			if (!e.IsInsideBounds)
				Release();
		};
		EndInteraction += (_, e) =>
		{
			var isTap = stopwatch.IsRunning && e.IsInsideBounds && (!CanBeHeld || stopwatch.Elapsed < TapDuration);
			Release();
			if (isTap)
				Tapped?.Invoke(this, EventArgs.Empty);
		};
	}

	void Press()
	{
		stopwatch.Restart();
		if (CanBeHeld)
			timer.Start();
	}

	void Release()
	{
		stopwatch.Reset();
		timer.Stop();
		Invalidate();
	}

	void OnTick()
	{
		Invalidate();
		if (stopwatch.Elapsed < HoldDuration)
			return;

		Release();
		Held?.Invoke(this, EventArgs.Empty);
	}

	public void Draw(ICanvas canvas, RectF dirtyRect)
	{
		var progress = (float)((stopwatch.Elapsed - TapDuration) / (HoldDuration - TapDuration));
		if (progress <= 0 || !CanBeHeld)
			return;

		canvas.FillColor = Palette.Current.Warning;
		canvas.FillRectangle(0, 0, dirtyRect.Width * Math.Min(progress, 1), dirtyRect.Height);
	}
}
