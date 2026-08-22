namespace NE.Colors.Terminal;

/// <summary>
/// Defines how much color a terminal can show, and therefore which escape sequence a color renders to.
/// </summary>
public enum ConsoleColorMode
{
    /// <summary>
    /// No color at all: every sequence comes back empty and painted text stays plain.
    /// </summary>
    NoColor = 0,

    /// <summary>
    /// The sixteen named slots, whose actual colors the terminal itself decides.
    /// </summary>
    Ansi16 = 1,

    /// <summary>
    /// The 256-entry xterm palette: sixteen slots, a 6x6x6 cube, and a 24-step gray ramp.
    /// </summary>
    Ansi256 = 2,

    /// <summary>
    /// Twenty-four bit color — the exact channels, unchanged.
    /// </summary>
    TrueColor = 3
}
