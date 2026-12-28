namespace Art.Drawing;

/// <summary>
/// One image of the animation of a pet. The distances are in pixels of the drawing.
/// </summary>
/// <param name="Shift">How far the pet is to the right.</param>
/// <param name="Height">How high the pet is above the ground.</param>
/// <param name="SymbolHeight">How high the symbol is above its lowest position.</param>
public record struct PetPose(
	PetEyes Eyes, int Shift = 0, int Height = 0, bool IsTailRaised = false, PetSymbol? Symbol = null, int SymbolHeight = 0);
