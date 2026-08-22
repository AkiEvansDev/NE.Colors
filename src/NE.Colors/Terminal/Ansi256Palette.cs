using System;
using System.Drawing;

namespace NE.Colors.Terminal;

/// <summary>
/// The 256-entry xterm palette: the sixteen slots, a 6x6x6 color cube, and a 24-step gray ramp.
/// </summary>
public static class Ansi256Palette
{
    private const int CubeStart = 16;

    private const int GrayStart = 232;

    private static readonly byte[] CubeLevels = [0, 95, 135, 175, 215, 255];

    // The first sixteen entries are the ANSI slots in SGR order, which is not ConsoleColor's numbering.
    private static readonly ConsoleColor[] SystemSlots =
    [
        ConsoleColor.Black, ConsoleColor.DarkRed, ConsoleColor.DarkGreen, ConsoleColor.DarkYellow,
        ConsoleColor.DarkBlue, ConsoleColor.DarkMagenta, ConsoleColor.DarkCyan, ConsoleColor.Gray,
        ConsoleColor.DarkGray, ConsoleColor.Red, ConsoleColor.Green, ConsoleColor.Yellow,
        ConsoleColor.Blue, ConsoleColor.Magenta, ConsoleColor.Cyan, ConsoleColor.White,
    ];

    /// <summary>
    /// The color of a palette entry. Entries below sixteen are the terminal's own slots, so their color is
    /// only the conventional one.
    /// </summary>
    public static Color ToColor(byte index)
    {
        if (index < CubeStart)
        {
            return Ansi16Palette.ToColor(SystemSlots[index]);
        }

        if (index >= GrayStart)
        {
            var level = (byte)(8 + (10 * (index - GrayStart)));
            return Color.FromArgb(level, level, level);
        }

        var offset = index - CubeStart;

        return Color.FromArgb(CubeLevels[offset / 36], CubeLevels[offset / 6 % 6], CubeLevels[offset % 6]);
    }

    /// <summary>
    /// Finds the palette entry that best stands in for a color.
    /// </summary>
    public static byte Nearest(Color color)
    {
        // Only the cube and the gray ramp are candidates: the first sixteen are whatever the terminal's theme
        // says they are, so matching against their conventional values would be matching against a guess.
        var cube = (byte)(CubeStart + (36 * NearestLevel(color.R)) + (6 * NearestLevel(color.G)) + NearestLevel(color.B));
        var gray = NearestGray(color);

        return Distance(color, ToColor(cube)) <= Distance(color, ToColor(gray)) ? cube : gray;
    }

    private static int NearestLevel(byte channel)
    {
        var best = 0;
        var bestDistance = int.MaxValue;

        for (var index = 0; index < CubeLevels.Length; index++)
        {
            var distance = Math.Abs(channel - CubeLevels[index]);

            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = index;
            }
        }

        return best;
    }

    private static byte NearestGray(Color color)
    {
        var average = (color.R + color.G + color.B) / 3;
        var step = (int)Math.Round((average - 8) / 10d, MidpointRounding.AwayFromZero);

        return (byte)(GrayStart + Math.Clamp(step, 0, 23));
    }

    private static int Distance(Color first, Color second)
    {
        var red = first.R - second.R;
        var green = first.G - second.G;
        var blue = first.B - second.B;

        return (red * red) + (green * green) + (blue * blue);
    }
}
