using System;
using System.Drawing;

namespace NE.Colors.Terminal;

/// <summary>
/// The sixteen ANSI slots: their conventional colors, and the nearest slot to an arbitrary color.
/// </summary>
public static class Ansi16Palette
{
    // Indexed by ConsoleColor, whose numbering is neither the SGR order nor the xterm order.
    private static readonly (byte SgrCode, byte Red, byte Green, byte Blue)[] Slots =
    [
        (30, 0, 0, 0),          // Black
        (34, 0, 0, 128),        // DarkBlue
        (32, 0, 128, 0),        // DarkGreen
        (36, 0, 128, 128),      // DarkCyan
        (31, 128, 0, 0),        // DarkRed
        (35, 128, 0, 128),      // DarkMagenta
        (33, 128, 128, 0),      // DarkYellow
        (37, 192, 192, 192),    // Gray
        (90, 128, 128, 128),    // DarkGray
        (94, 0, 0, 255),        // Blue
        (92, 0, 255, 0),        // Green
        (96, 0, 255, 255),      // Cyan
        (91, 255, 0, 0),        // Red
        (95, 255, 0, 255),      // Magenta
        (93, 255, 255, 0),      // Yellow
        (97, 255, 255, 255),    // White
    ];

    // Below this spread between the strongest and the weakest channel a color reads as gray, and matching it
    // by hue would pick a hue out of rounding noise.
    private const int GraySaturationThreshold = 60;

    // A slot and a color are both "bright" or both "dark"; crossing that line costs half a hue step.
    private const int BrightChannelThreshold = 160;

    /// <summary>
    /// The conventional color of a slot. A terminal is free to render it differently, and most themes do.
    /// </summary>
    public static Color ToColor(ConsoleColor color)
    {
        (_, var red, var green, var blue) = Slot(color);
        return Color.FromArgb(red, green, blue);
    }

    private static (byte SgrCode, byte Red, byte Green, byte Blue) Slot(ConsoleColor color)
    {
        var index = (int)color;

        if (index < 0 || index >= Slots.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(color), color, "Unknown console color.");
        }

        return Slots[index];
    }

    /// <summary>
    /// Finds the slot that best stands in for a color: the nearest gray if it reads as gray, the nearest hue
    /// at a matching brightness otherwise.
    /// </summary>
    public static ConsoleColor Nearest(Color color)
    {
        var strongest = Math.Max(color.R, Math.Max(color.G, color.B));
        var weakest = Math.Min(color.R, Math.Min(color.G, color.B));

        return strongest - weakest < GraySaturationThreshold ? NearestGray(strongest) : NearestHue(color, strongest);
    }

    private static ConsoleColor NearestGray(int strongest)
    {
        ConsoleColor best = ConsoleColor.Black;
        var bestDistance = int.MaxValue;

        for (var index = 0; index < Slots.Length; index++)
        {
            (byte SgrCode, byte Red, byte Green, byte Blue) slot = Slots[index];

            if (!IsGray(slot))
            {
                continue;
            }

            var distance = Math.Abs(strongest - slot.Red);

            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = (ConsoleColor)index;
            }
        }

        return best;
    }

    private static bool IsGray((byte SgrCode, byte Red, byte Green, byte Blue) slot)
        => slot.Red == slot.Green && slot.Green == slot.Blue;

    private static ConsoleColor NearestHue(Color color, int strongest)
    {
        var hue = Hue(color.R, color.G, color.B);
        var wantBright = strongest >= BrightChannelThreshold;

        ConsoleColor best = ConsoleColor.Black;
        var bestDistance = double.MaxValue;

        for (var index = 0; index < Slots.Length; index++)
        {
            (byte SgrCode, byte Red, byte Green, byte Blue) slot = Slots[index];

            if (IsGray(slot))
            {
                continue;
            }

            var distance = HueDistance(hue, Hue(slot.Red, slot.Green, slot.Blue));
            var isSlotBright = Math.Max(slot.Red, Math.Max(slot.Green, slot.Blue)) >= BrightChannelThreshold;

            if (wantBright != isSlotBright)
            {
                distance += 0.5d;
            }

            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = (ConsoleColor)index;
            }
        }

        return best;
    }

    private static double Hue(byte red, byte green, byte blue)
    {
        var strongest = Math.Max(red, Math.Max(green, blue));
        var weakest = Math.Min(red, Math.Min(green, blue));
        var spread = strongest - weakest;

        if (spread == 0)
        {
            return 0d;
        }

        var hue = strongest == red
            ? (green - blue) / (double)spread
            : strongest == green ? 2d + ((blue - red) / (double)spread) : 4d + ((red - green) / (double)spread);

        hue *= 60d;

        return hue < 0d ? hue + 360d : hue;
    }

    // In sixtieths of a circle, the short way round.
    private static double HueDistance(double first, double second)
    {
        var difference = Math.Abs(first - second);

        return Math.Min(difference, 360d - difference) / 60d;
    }

    /// <summary>
    /// The SGR parameter that selects a slot as the foreground: 30-37 for the dark eight, 90-97 for the bright.
    /// </summary>
    internal static byte ToSgrCode(ConsoleColor color)
        => Slot(color).SgrCode;
}
