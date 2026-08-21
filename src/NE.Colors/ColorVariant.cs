using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;

namespace NE.Colors;

/// <summary>
/// Represents a named palette color with optional tint, shade, and opacity adjustments.
/// </summary>
public readonly record struct ColorVariant(ColorName Name, ColorAdjustment Adjustment = ColorAdjustment.None, int Factor = 0, byte Opacity = 255)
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

        { ColorName.SolarAmber,     Color.FromArgb(200, 100, 40)  },
        { ColorName.NebulaGold,     Color.FromArgb(240, 240, 80)  },
        { ColorName.LunarYellow,    Color.FromArgb(240, 240, 160) },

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
    /// Determines whether the resolved color is visually light.
    /// </summary>
    public bool IsLight()
    {
        Color color = ToColor();
        var brightness = (color.R * 0.299d) + (color.G * 0.587d) + (color.B * 0.114d);
        return brightness > 128d;
    }

    /// <summary>
    /// Returns a copy of this variant with a different opacity, keeping the name/adjustment/factor.
    /// </summary>
    public ColorVariant WithOpacity(byte opacity = 255)
        => new(Name, Adjustment, Factor, opacity);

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

        Color color = Colors[Name];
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
    /// Validates the color name and adjustment factor.
    /// </summary>
    public void Validate()
    {
        if (!Colors.ContainsKey(Name))
        {
            throw new ArgumentOutOfRangeException(nameof(Name), Name, "Unknown palette color.");
        }

        if (Factor is < MinFactor or > MaxFactor)
        {
            throw new ArgumentOutOfRangeException(nameof(Factor), Factor, $"The adjustment factor must be between {MinFactor} and {MaxFactor}.");
        }
    }

    public override string ToString()
        => ToHex();
}
