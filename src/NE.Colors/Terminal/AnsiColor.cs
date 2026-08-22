using System;
using System.Drawing;

namespace NE.Colors.Terminal;

/// <summary>
/// Renders palette colors as ANSI escape sequences, downgraded to whatever the terminal can show.
/// </summary>
/// <remarks>
/// A terminal has no alpha channel, so <see cref="ColorVariant.Opacity"/> is dropped here; a tint or a shade
/// is the way to soften a color on a terminal. Which <see cref="ConsoleColorMode"/> applies is the caller's to
/// decide — detecting the terminal is not this package's business.
/// </remarks>
public static class AnsiColor
{
    /// <summary>
    /// Returns the terminal to its default color and style.
    /// </summary>
    public const string Reset = "\u001b[0m";

    /// <summary>
    /// Wraps text in a foreground color and a reset, or returns it unchanged when color is off.
    /// </summary>
    public static string Paint(string text, ColorVariant foreground, ConsoleColorMode mode = ConsoleColorMode.TrueColor)
        => Around(text, foreground.ToAnsiForeground(mode));

    /// <summary>
    /// Wraps text in a foreground and a background color and a reset, or returns it unchanged when color is off.
    /// </summary>
    public static string Paint(string text, ColorVariant foreground, ColorVariant background, ConsoleColorMode mode = ConsoleColorMode.TrueColor)
        => Around(text, string.Concat(foreground.ToAnsiForeground(mode), background.ToAnsiBackground(mode)));

    // An empty prefix is the NoColor mode: there is nothing to reset, so the reset would be the only sequence left.
    private static string Around(string text, string prefix)
        => prefix.Length == 0 ? text : string.Concat(prefix, text, Reset);

    /// <summary>
    /// The escape sequence that selects this color as the foreground.
    /// </summary>
    public static string ToAnsiForeground(this ColorVariant variant, ConsoleColorMode mode = ConsoleColorMode.TrueColor)
        => Sequence(variant.ToAnsiParameters(mode));

    /// <summary>
    /// The escape sequence that selects this color as the background.
    /// </summary>
    public static string ToAnsiBackground(this ColorVariant variant, ConsoleColorMode mode = ConsoleColorMode.TrueColor)
        => Sequence(variant.ToAnsiParameters(mode, isBackground: true));

    private static string Sequence(string parameters)
        => parameters.Length == 0 ? string.Empty : string.Concat("\u001b[", parameters, "m");

    /// <summary>
    /// The SGR parameters for this color, without the escape and the terminator — for a caller composing one
    /// prefix out of a color and something else, such as bold.
    /// </summary>
    public static string ToAnsiParameters(this ColorVariant variant, ConsoleColorMode mode = ConsoleColorMode.TrueColor, bool isBackground = false)
    {
        // Resolved before the mode is read, so an invalid variant throws whether colour is on or off. Letting
        // NoColor skip it would hide a bad colour on exactly the machine that runs with NO_COLOR set.
        Color color = variant.ToColor();

        return mode switch
        {
            ConsoleColorMode.TrueColor => TrueColorParameters(color, isBackground),
            ConsoleColorMode.Ansi256 => IndexedParameters(Ansi256Palette.Nearest(color), isBackground),
            ConsoleColorMode.Ansi16 => SlotParameters(Ansi16Palette.Nearest(color), isBackground),
            ConsoleColorMode.NoColor => string.Empty,
            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown console color mode.")
        };
    }

    private static string TrueColorParameters(Color color, bool isBackground)
    {
        // "48;2;255;255;255" is as long as it gets.
        Span<char> buffer = stackalloc char[16];
        var length = WriteSelector(buffer, isBackground, selector: '2');

        AppendNumber(buffer, ref length, color.R);
        buffer[length++] = ';';
        AppendNumber(buffer, ref length, color.G);
        buffer[length++] = ';';
        AppendNumber(buffer, ref length, color.B);

        return buffer[..length].ToString();
    }

    // 38 or 48, then the selector — 2 for the exact channels, 5 for a palette entry.
    private static int WriteSelector(Span<char> buffer, bool isBackground, char selector)
    {
        buffer[0] = isBackground ? '4' : '3';
        buffer[1] = '8';
        buffer[2] = ';';
        buffer[3] = selector;
        buffer[4] = ';';

        return 5;
    }

    private static void AppendNumber(Span<char> buffer, ref int length, int value)
    {
        if (value >= 100)
        {
            buffer[length++] = (char)('0' + (value / 100));
        }

        if (value >= 10)
        {
            buffer[length++] = (char)('0' + (value / 10 % 10));
        }

        buffer[length++] = (char)('0' + (value % 10));
    }

    private static string IndexedParameters(byte index, bool isBackground)
    {
        // "48;5;255" is as long as it gets.
        Span<char> buffer = stackalloc char[8];
        var length = WriteSelector(buffer, isBackground, selector: '5');

        AppendNumber(buffer, ref length, index);

        return buffer[..length].ToString();
    }

    // A background parameter is its foreground parameter plus ten: 30-37 become 40-47, 90-97 become 100-107.
    private static string SlotParameters(ConsoleColor color, bool isBackground)
    {
        Span<char> buffer = stackalloc char[3];
        var length = 0;

        AppendNumber(buffer, ref length, Ansi16Palette.ToSgrCode(color) + (isBackground ? 10 : 0));

        return buffer[..length].ToString();
    }

    /// <summary>
    /// The escape sequence that selects a terminal slot as the foreground, in every mode but
    /// <see cref="ConsoleColorMode.NoColor"/>.
    /// </summary>
    public static string ToAnsiForeground(this ConsoleColor color, ConsoleColorMode mode = ConsoleColorMode.TrueColor)
        => Sequence(color.ToAnsiParameters(mode));

    /// <summary>
    /// The escape sequence that selects a terminal slot as the background, in every mode but
    /// <see cref="ConsoleColorMode.NoColor"/>.
    /// </summary>
    public static string ToAnsiBackground(this ConsoleColor color, ConsoleColorMode mode = ConsoleColorMode.TrueColor)
        => Sequence(color.ToAnsiParameters(mode, isBackground: true));

    /// <summary>
    /// The SGR parameters for a terminal slot, without the escape and the terminator.
    /// </summary>
    /// <remarks>
    /// A slot needs no downgrading, so every mode but <see cref="ConsoleColorMode.NoColor"/> renders it the
    /// same way. The mode is still read rather than ignored: an unknown one is as much a caller's mistake here
    /// as it is for a variant.
    /// </remarks>
    public static string ToAnsiParameters(this ConsoleColor color, ConsoleColorMode mode = ConsoleColorMode.TrueColor, bool isBackground = false)
        => mode switch
        {
            ConsoleColorMode.TrueColor or ConsoleColorMode.Ansi256 or ConsoleColorMode.Ansi16 => SlotParameters(color, isBackground),
            ConsoleColorMode.NoColor => string.Empty,
            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown console color mode.")
        };

    /// <summary>
    /// The terminal slot that best stands in for this color, for a console driven through
    /// <c>Console.ForegroundColor</c> rather than escape sequences.
    /// </summary>
    public static ConsoleColor ToConsoleColor(this ColorVariant variant)
        => Ansi16Palette.Nearest(variant.ToColor());

    /// <summary>
    /// The 256-color palette entry that best stands in for this color.
    /// </summary>
    public static byte ToAnsi256Index(this ColorVariant variant)
        => Ansi256Palette.Nearest(variant.ToColor());
}
