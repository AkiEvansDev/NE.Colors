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
        => Wrap(text, foreground.ToAnsiForeground(mode));

    /// <summary>
    /// Wraps text in a foreground and a background color and a reset, or returns it unchanged when color is off.
    /// </summary>
    public static string Paint(string text, ColorVariant foreground, ColorVariant background, ConsoleColorMode mode = ConsoleColorMode.TrueColor)
        => Wrap(text, string.Concat(foreground.ToAnsiForeground(mode), background.ToAnsiBackground(mode)));

    // An empty prefix is the NoColor mode: there is nothing to reset, so the reset would be the only sequence left.
    private static string Wrap(string text, string prefix)
        => prefix.Length == 0 ? text : string.Concat(prefix, text, Reset);

    /// <summary>
    /// The escape sequence that selects this color as the foreground.
    /// </summary>
    public static string ToAnsiForeground(this ColorVariant variant, ConsoleColorMode mode = ConsoleColorMode.TrueColor)
        => Sequence(variant, mode, isBackground: false);

    /// <summary>
    /// The escape sequence that selects this color as the background.
    /// </summary>
    public static string ToAnsiBackground(this ColorVariant variant, ConsoleColorMode mode = ConsoleColorMode.TrueColor)
        => Sequence(variant, mode, isBackground: true);

    private static string Sequence(ColorVariant variant, ConsoleColorMode mode, bool isBackground)
    {
        // Resolved before the mode is read, so an invalid variant throws whether colour is on or off. Letting
        // NoColor skip it would hide a bad colour on exactly the machine that runs with NO_COLOR set.
        Color color = variant.ToColor();

        return mode switch
        {
            ConsoleColorMode.TrueColor => TrueColorSequence(color, isBackground),
            ConsoleColorMode.Ansi256 => IndexedSequence(Ansi256Palette.Nearest(color), isBackground),
            ConsoleColorMode.Ansi16 => SlotSequence(Ansi16Palette.Nearest(color), isBackground),
            ConsoleColorMode.NoColor => string.Empty,
            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown console color mode.")
        };
    }

    private static string TrueColorSequence(Color color, bool isBackground)
    {
        // The longest form is nineteen characters, ESC through the closing "m".
        Span<char> buffer = stackalloc char[19];
        var length = WriteIntroducer(buffer, isBackground, selector: '2');

        AppendNumber(buffer, ref length, color.R);
        buffer[length++] = ';';
        AppendNumber(buffer, ref length, color.G);
        buffer[length++] = ';';
        AppendNumber(buffer, ref length, color.B);
        buffer[length++] = 'm';

        return buffer[..length].ToString();
    }

    // ESC, "[", then 38 or 48, then the selector — 2 for the exact channels, 5 for a palette entry.
    private static int WriteIntroducer(Span<char> buffer, bool isBackground, char selector)
    {
        buffer[0] = '\u001b';
        buffer[1] = '[';
        buffer[2] = isBackground ? '4' : '3';
        buffer[3] = '8';
        buffer[4] = ';';
        buffer[5] = selector;
        buffer[6] = ';';

        return 7;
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

    private static string IndexedSequence(byte index, bool isBackground)
    {
        // The longest form is twelve characters, ESC through the closing "m".
        Span<char> buffer = stackalloc char[12];
        var length = WriteIntroducer(buffer, isBackground, selector: '5');

        AppendNumber(buffer, ref length, index);
        buffer[length++] = 'm';

        return buffer[..length].ToString();
    }

    // A background parameter is its foreground parameter plus ten: 30-37 become 40-47, 90-97 become 100-107.
    private static string SlotSequence(ConsoleColor color, bool isBackground)
    {
        // The longest form is seven characters, ESC through the closing "m".
        Span<char> buffer = stackalloc char[7];
        buffer[0] = '\u001b';
        buffer[1] = '[';
        var length = 2;

        AppendNumber(buffer, ref length, Ansi16Palette.ToSgrCode(color) + (isBackground ? 10 : 0));
        buffer[length++] = 'm';

        return buffer[..length].ToString();
    }

    /// <summary>
    /// The escape sequence that selects a terminal slot as the foreground, in every mode but
    /// <see cref="ConsoleColorMode.NoColor"/>.
    /// </summary>
    public static string ToAnsiForeground(this ConsoleColor color, ConsoleColorMode mode = ConsoleColorMode.TrueColor)
        => Sequence(color, mode, isBackground: false);

    /// <summary>
    /// The escape sequence that selects a terminal slot as the background, in every mode but
    /// <see cref="ConsoleColorMode.NoColor"/>.
    /// </summary>
    public static string ToAnsiBackground(this ConsoleColor color, ConsoleColorMode mode = ConsoleColorMode.TrueColor)
        => Sequence(color, mode, isBackground: true);

    // A slot needs no downgrading, so every mode but NoColor renders it the same way. The mode is still read
    // rather than ignored: an unknown one is as much a caller's mistake here as it is for a variant.
    private static string Sequence(ConsoleColor color, ConsoleColorMode mode, bool isBackground)
        => mode switch
        {
            ConsoleColorMode.TrueColor or ConsoleColorMode.Ansi256 or ConsoleColorMode.Ansi16 => SlotSequence(color, isBackground),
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
