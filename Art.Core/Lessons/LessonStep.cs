using Art.Models;

namespace Art.Lessons;

/// <summary>
/// A gesture that the player has to make during a lesson.
/// </summary>
public record LessonStep(LessonGesture Gesture, string Message, int Digit = 0, Position Cell = default);
