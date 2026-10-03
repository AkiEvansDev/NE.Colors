using System;
using System.Drawing;

namespace NE.Colors;

public readonly partial record struct ColorVariant
{
    /// <summary>
    /// Finds the palette name, adjustment and factor that look closest to a color, carrying its alpha over as the
    /// opacity.
    /// </summary>
    public static ColorVariant Nearest(Color color)
        => Nearest(color.R, color.G, color.B, color.A);

    /// <summary>
    /// Finds the palette name, adjustment and factor that look closest to a color, keeping the given opacity.
    /// </summary>
    /// <remarks>
    /// Closeness is the distance in OKLab, not in sRGB, where equal steps do not look equal. Every name is tried
    /// unadjusted and at every shade and tint step; on a tie the lower name wins, then no adjustment, then the
    /// smaller factor.
    /// </remarks>
    public static ColorVariant Nearest(byte red, byte green, byte blue, byte opacity = 255)
    {
        (var l, var a, var b) = Srgb.ToOkLab(red, green, blue);
        (ColorVariant Variant, double L, double A, double B)[] candidates = NearestCandidates.All;

        var best = 0;
        var bestDistance = double.MaxValue;

        for (var index = 0; index < candidates.Length; index++)
        {
            (_, var candidateL, var candidateA, var candidateB) = candidates[index];
            var distance = Square(l - candidateL) + Square(a - candidateA) + Square(b - candidateB);

            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = index;
            }
        }

        return candidates[best].Variant with { Opacity = opacity };

        static double Square(double value)
        {
            return value * value;
        }
    }

    /// <summary>
    /// The palette variant that looks closest to the color this one resolves to, with the same opacity — the way
    /// back from an explicit <see cref="Rgb"/> to a name.
    /// </summary>
    public ColorVariant ToNearestNamed()
        => Nearest(ToColor());

    // A nested class so the table is built on the first search rather than with the palette, and so it is built
    // after the palette: a static initializer in another part of a partial type has no defined order against it.
    private static class NearestCandidates
    {
        public static (ColorVariant Variant, double L, double A, double B)[] All { get; } = Build();

        private static (ColorVariant Variant, double L, double A, double B)[] Build()
        {
            Array names = Enum.GetValues(typeof(ColorName));
            var steps = 1 + (2 * MaxFactor);
            (ColorVariant Variant, double L, double A, double B)[] candidates = new (ColorVariant, double, double, double)[names.Length * steps];
            var count = 0;

            // Enum.GetValues sorts by value, and the order here is the tie-break the remarks on Nearest promise.
            foreach (ColorName name in names)
            {
                Add(new ColorVariant(name));

                for (var factor = MinFactor + 1; factor <= MaxFactor; factor++)
                {
                    Add(new ColorVariant(name, ColorAdjustment.Shade, factor));
                }

                for (var factor = MinFactor + 1; factor <= MaxFactor; factor++)
                {
                    Add(new ColorVariant(name, ColorAdjustment.Tint, factor));
                }
            }

            return candidates;

            void Add(ColorVariant variant)
            {
                Color color = variant.ToColor();
                (var l, var a, var b) = Srgb.ToOkLab(color.R, color.G, color.B);
                candidates[count++] = (variant, l, a, b);
            }
        }
    }
}
