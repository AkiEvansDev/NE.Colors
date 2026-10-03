using System;

namespace NE.Colors;

/// <summary>
/// The sRGB transfer curve, and the two spaces built on it: WCAG relative luminance and OKLab.
/// </summary>
internal static class Srgb
{
    /// <summary>
    /// Relative luminance as WCAG defines it, from 0 for black to 1 for white.
    /// </summary>
    public static double RelativeLuminance(byte red, byte green, byte blue)
        => (0.2126d * Linear(red)) + (0.7152d * Linear(green)) + (0.0722d * Linear(blue));

    private static double Linear(byte channel)
    {
        var value = channel / 255d;

        return value <= 0.04045d ? value / 12.92d : Math.Pow((value + 0.055d) / 1.055d, 2.4d);
    }

    /// <summary>
    /// The color in OKLab, where a straight-line distance is close to how different two colors look.
    /// </summary>
    public static (double L, double A, double B) ToOkLab(byte red, byte green, byte blue)
    {
        double r = Linear(red), g = Linear(green), b = Linear(blue);

        var l = Math.Cbrt((0.4122214708d * r) + (0.5363325363d * g) + (0.0514459929d * b));
        var m = Math.Cbrt((0.2119034982d * r) + (0.6806995451d * g) + (0.1073969566d * b));
        var s = Math.Cbrt((0.0883024619d * r) + (0.2817188376d * g) + (0.6299787005d * b));

        return (
            (0.2104542553d * l) + (0.7936177850d * m) - (0.0040720468d * s),
            (1.9779984951d * l) - (2.4285922050d * m) + (0.4505937099d * s),
            (0.0259040371d * l) + (0.7827717662d * m) - (0.8086757660d * s)
        );
    }
}
