using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;

namespace NE.Colors;

/// <summary>
/// Represents a palette color — named, or an explicit RGB — with optional tint, shade, and opacity
/// adjustments.
/// </summary>
public readonly partial record struct ColorVariant(ColorName Name, ColorAdjustment Adjustment = ColorAdjustment.None, int Factor = 0, byte Opacity = 255)
{
    /// <summary>
    /// The lowest accepted <see cref="Factor"/>.
    /// </summary>
    public const int MinFactor = 0;

    /// <summary>
    /// The highest accepted <see cref="Factor"/>: a full tint reaches white, a full shade reaches black.
    /// </summary>
    public const int MaxFactor = 10;

    private static Dictionary<ColorName, Color> Colors { get; } = new()
    {
        { ColorName.IronFog,        Color.FromArgb(120, 120, 120) },
        { ColorName.SilverNight,    Color.FromArgb(100, 120, 140) },
        { ColorName.BronzeDusk,     Color.FromArgb(140, 120, 120) },

        { ColorName.StellarRed,     Color.FromArgb(180, 40, 40)   },
        { ColorName.NebulaRose,     Color.FromArgb(240, 80, 120)  },
        { ColorName.LunarPink,      Color.FromArgb(240, 140, 180) },
        { ColorName.PulsarMagenta,  Color.FromArgb(200, 60, 160)  },

        { ColorName.SolarAmber,     Color.FromArgb(200, 100, 40)  },
        { ColorName.NebulaLemon,    Color.FromArgb(240, 240, 80)  },
        { ColorName.LunarYellow,    Color.FromArgb(240, 240, 160) },
        { ColorName.SolarGold,      Color.FromArgb(230, 180, 30)  },

        { ColorName.EclipseOlive,   Color.FromArgb(100, 120, 60)  },
        { ColorName.NebulaLime,     Color.FromArgb(160, 180, 80)  },
        { ColorName.LunarSage,      Color.FromArgb(200, 220, 160) },

        { ColorName.AuroraGreen,    Color.FromArgb(40, 120, 40)   },
        { ColorName.NebulaMint,     Color.FromArgb(100, 160, 100) },
        { ColorName.LunarFern,      Color.FromArgb(140, 180, 140) },

        { ColorName.AstralTeal,     Color.FromArgb(0, 110, 100)   },
        { ColorName.NebulaCyan,     Color.FromArgb(40, 180, 180)  },
        { ColorName.LunarMoss,      Color.FromArgb(120, 200, 200) },

        { ColorName.QuantumBlue,    Color.FromArgb(40, 80, 160)   },
        { ColorName.NebulaAqua,     Color.FromArgb(80, 140, 200)  },
        { ColorName.LunarAzure,     Color.FromArgb(160, 180, 220) },

        { ColorName.NovaPurple,     Color.FromArgb(80, 60, 180)   },
        { ColorName.NebulaViolet,   Color.FromArgb(160, 100, 200) },
        { ColorName.LunarLavender,  Color.FromArgb(180, 160, 220) },

        { ColorName.Comet,          Color.FromArgb(80, 200, 80)   },
        { ColorName.Flare,          Color.FromArgb(220, 80, 80)   },
        { ColorName.Ember,          Color.FromArgb(220, 120, 80)  },
        { ColorName.Photon,         Color.FromArgb(240, 220, 120) },
        { ColorName.Vortex,         Color.FromArgb(180, 140, 250) },
        { ColorName.Halo,           Color.FromArgb(180, 180, 250) },
    };

    /// <summary>
    /// An explicit color, as <c>0xRRGGBB</c>, standing in place of <see cref="Name"/>.
    /// </summary>
    /// <remarks>
    /// A palette name is what a variant normally carries, and it is what keeps a design coherent. This is for
    /// the case the palette cannot answer: a colour a person picked, or one that arrived from outside. Set, it
    /// wins over the name; everything else — adjustment, factor, opacity — applies to it identically, so a
    /// picked colour tints and shades like every other.
    /// </remarks>
    public int? Rgb { get; init; }

    /// <summary>
    /// Creates a variant from an explicit color rather than a palette name.
    /// </summary>
    public static ColorVariant FromRgb(byte red, byte green, byte blue, ColorAdjustment adjustment = ColorAdjustment.None, int factor = 0, byte opacity = 255)
        => new(default, adjustment, factor, opacity) { Rgb = (red << 16) | (green << 8) | blue };

    /// <summary>
    /// Creates a variant from an explicit color rather than a palette name.
    /// </summary>
    public static ColorVariant FromColor(Color color, ColorAdjustment adjustment = ColorAdjustment.None, int factor = 0)
        => FromRgb(color.R, color.G, color.B, adjustment, factor, color.A);

    /// <summary>
    /// Reads a variant from <c>#RGB</c>, <c>#RGBA</c>, <c>#RRGGBB</c> or <c>#RRGGBBAA</c>, with or without the
    /// leading hash.
    /// </summary>
    public static bool TryParseHex(string? text, out ColorVariant variant)
    {
        variant = default;

        if (string.IsNullOrWhiteSpace(text))
            return false;

        ReadOnlySpan<char> digits = text.AsSpan().Trim();

        if (digits.Length > 0 && digits[0] == '#')
            digits = digits[1..];

        // Three and four digits are the shorthands every stylesheet accepts: each one stands for a doubled pair.
        if (digits.Length is 3 or 4)
        {
            Span<char> expanded = stackalloc char[8];

            for (var i = 0; i < digits.Length; i++)
            {
                expanded[i * 2] = digits[i];
                expanded[(i * 2) + 1] = digits[i];
            }

            return TryParseDigits(expanded[..(digits.Length * 2)], out variant);
        }

        return digits.Length is 6 or 8 && TryParseDigits(digits, out variant);
    }

    private static bool TryParseDigits(ReadOnlySpan<char> digits, out ColorVariant variant)
    {
        variant = default;

        if (!TryParseByte(digits[..2], out var red)
            || !TryParseByte(digits[2..4], out var green)
            || !TryParseByte(digits[4..6], out var blue))
        {
            return false;
        }

        byte opacity = 255;

        if (digits.Length == 8 && !TryParseByte(digits[6..8], out opacity))
            return false;

        variant = FromRgb(red, green, blue, opacity: opacity);
        return true;
    }

    // AllowHexSpecifier alone: HexNumber also admits surrounding whitespace, which let "# 1 2 3" read as #010203.
    private static bool TryParseByte(ReadOnlySpan<char> digits, out byte value)
        => byte.TryParse(digits, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out value);

    /// <summary>
    /// Determines whether the resolved color is light: black text on it has more contrast than white. Opacity is
    /// ignored.
    /// </summary>
    public bool IsLight()
    {
        Color color = ToColor();
        var luminance = Srgb.RelativeLuminance(color.R, color.G, color.B);

        // The WCAG contrast against black, (L + 0.05) / 0.05, beats the one against white, 1.05 / (L + 0.05).
        // The YIQ brightness this replaced disagreed on 26 palette steps, NebulaCyan Shade 1 among them: 3.1:1
        // with white ink, 6.8:1 with black.
        return (luminance + 0.05d) * (luminance + 0.05d) > 1.05d * 0.05d;
    }

    /// <summary>
    /// Returns a copy of this variant with a different opacity, keeping the name/adjustment/factor.
    /// </summary>
    public ColorVariant WithOpacity(byte opacity = 255)
        => this with { Opacity = opacity };

    /// <summary>
    /// Converts the resolved color to an eight-digit RGBA hex string.
    /// </summary>
    public string ToHex()
    {
        Color color = ToColor();

        return string.Create(
            9,
            color,
            static (span, value) =>
            {
                span[0] = '#';
                _ = value.R.TryFormat(span.Slice(1, 2), out _, "X2", CultureInfo.InvariantCulture);
                _ = value.G.TryFormat(span.Slice(3, 2), out _, "X2", CultureInfo.InvariantCulture);
                _ = value.B.TryFormat(span.Slice(5, 2), out _, "X2", CultureInfo.InvariantCulture);
                _ = value.A.TryFormat(span.Slice(7, 2), out _, "X2", CultureInfo.InvariantCulture);
            }
        );
    }

    /// <summary>
    /// Resolves the variant to a drawing color.
    /// </summary>
    public Color ToColor()
    {
        Validate();

        Color color = Rgb is int rgb
            ? Color.FromArgb((rgb >> 16) & 0xFF, (rgb >> 8) & 0xFF, rgb & 0xFF)
            : Colors[Name];

        var normalizedFactor = Factor / 10d;

        return Adjustment switch
        {
            ColorAdjustment.Shade => Color.FromArgb(
                Opacity,
                ClampToByte(color.R * (1d - normalizedFactor)),
                ClampToByte(color.G * (1d - normalizedFactor)),
                ClampToByte(color.B * (1d - normalizedFactor))
            ),
            ColorAdjustment.Tint => Color.FromArgb(
                Opacity,
                ClampToByte(color.R + ((255d - color.R) * normalizedFactor)),
                ClampToByte(color.G + ((255d - color.G) * normalizedFactor)),
                ClampToByte(color.B + ((255d - color.B) * normalizedFactor))
            ),
            // Opacity applies with no adjustment too. The original dropped it here, so WithOpacity() on an
            // unadjusted variant silently did nothing.
            ColorAdjustment.None => Color.FromArgb(Opacity, color),
            _ => throw new ArgumentOutOfRangeException(nameof(Adjustment), Adjustment, "Unknown color adjustment.")
        };

        static byte ClampToByte(double value)
        {
            return (byte)Math.Clamp((int)Math.Round(value, MidpointRounding.AwayFromZero), byte.MinValue, byte.MaxValue);
        }
    }

    /// <summary>
    /// Validates the color name, the adjustment and its factor.
    /// </summary>
    public void Validate()
    {
        if (Rejection() is ArgumentOutOfRangeException rejection)
        {
            throw rejection;
        }
    }

    // The same rules as an object rather than a throw, so ToString() can ask whether a variant resolves
    // without having to catch the answer. Nothing is allocated when it does.
    private ArgumentOutOfRangeException? Rejection()
    {
        if (Rgb is int rgb && (rgb < 0 || rgb > 0xFFFFFF))
        {
            return new ArgumentOutOfRangeException(nameof(Rgb), rgb, "An explicit color must be 0xRRGGBB.");
        }

        if (Rgb is null && !Colors.ContainsKey(Name))
        {
            return new ArgumentOutOfRangeException(nameof(Name), Name, "Unknown palette color.");
        }

        if (Adjustment is not (ColorAdjustment.None or ColorAdjustment.Shade or ColorAdjustment.Tint))
        {
            return new ArgumentOutOfRangeException(nameof(Adjustment), Adjustment, "Unknown color adjustment.");
        }

        if (Factor is < MinFactor or > MaxFactor)
        {
            return new ArgumentOutOfRangeException(nameof(Factor), Factor, $"The adjustment factor must be between {MinFactor} and {MaxFactor}.");
        }

        return null;
    }

    // A debugger watch and a log line both reach for ToString, so it reports a variant that does not resolve
    // rather than throwing at exactly the moment someone is trying to see what is wrong with it.
    public override string ToString()
        => Rejection() is null
            ? ToHex()
            : $"ColorVariant {{ Name = {Name}, Adjustment = {Adjustment}, Factor = {Factor}, Opacity = {Opacity}, Rgb = {Rgb} }}";
}
