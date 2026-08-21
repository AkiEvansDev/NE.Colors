namespace NE.Colors;

/// <summary>
/// Defines how a color is adjusted from its base value.
/// </summary>
public enum ColorAdjustment
{
    /// <summary>
    /// No adjustment is applied.
    /// </summary>
    None = 0,

    /// <summary>
    /// The color is darkened.
    /// </summary>
    Shade = 1,

    /// <summary>
    /// The color is lightened.
    /// </summary>
    Tint = 2
}
