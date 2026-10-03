using System.ComponentModel;

namespace NE.Colors;

/// <summary>
/// Defines the named colors the palette resolves.
/// </summary>
public enum ColorName
{
    // Neutral
    [Description("Iron Fog")]
    IronFog = 0,

    [Description("Silver Night")]
    SilverNight = 1,

    [Description("Bronze Dusk")]
    BronzeDusk = 2,


    // Red / Pink
    [Description("Stellar Red")]
    StellarRed = 10,

    [Description("Nebula Rose")]
    NebulaRose = 11,

    [Description("Lunar Pink")]
    LunarPink = 12,

    [Description("Pulsar Magenta")]
    PulsarMagenta = 13,


    // Orange / Yellow
    [Description("Solar Amber")]
    SolarAmber = 20,

    [Description("Nebula Lemon")]
    NebulaLemon = 21,

    [Description("Lunar Yellow")]
    LunarYellow = 22,

    [Description("Solar Gold")]
    SolarGold = 23,


    // Olive / Lime
    [Description("Eclipse Olive")]
    EclipseOlive = 30,

    [Description("Nebula Lime")]
    NebulaLime = 31,

    [Description("Lunar Sage")]
    LunarSage = 32,


    // Green
    [Description("Aurora Green")]
    AuroraGreen = 40,

    [Description("Nebula Mint")]
    NebulaMint = 41,

    [Description("Lunar Fern")]
    LunarFern = 42,


    // Teal / Cyan
    [Description("Astral Teal")]
    AstralTeal = 50,

    [Description("Nebula Cyan")]
    NebulaCyan = 51,

    [Description("Lunar Moss")]
    LunarMoss = 52,


    // Blue
    [Description("Quantum Blue")]
    QuantumBlue = 60,

    [Description("Nebula Aqua")]
    NebulaAqua = 61,

    [Description("Lunar Azure")]
    LunarAzure = 62,


    // Purple
    [Description("Nova Purple")]
    NovaPurple = 70,

    [Description("Nebula Violet")]
    NebulaViolet = 71,

    [Description("Lunar Lavender")]
    LunarLavender = 72,


    // Accent
    [Description("Comet")]
    Comet = 80,

    [Description("Flare")]
    Flare = 81,

    [Description("Ember")]
    Ember = 82,

    [Description("Photon")]
    Photon = 83,

    [Description("Vortex")]
    Vortex = 84,

    [Description("Halo")]
    Halo = 85
}
