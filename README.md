# NE.Colors

A named colour palette that resolves to RGBA: 30 colours, each adjustable by a tint or a shade in ten steps
and by an opacity, rendering to `System.Drawing.Color` or to an eight-digit hex string.

Targets `netstandard2.1`. No dependencies.

## Install

```
dotnet add package NE.Colors
```

Released to [nuget.org](https://www.nuget.org/packages/NE.Colors).

## A first look

```csharp
using System.Drawing;
using NE.Colors;

var teal = new ColorVariant(ColorName.AstralTeal);

Color color = teal.ToColor();          // 0, 110, 100, alpha 255
var hex = teal.ToHex();                // "#006E64FF"
var light = teal.IsLight();            // false

// A tint moves towards white, a shade towards black, in ten steps.
var pale = new ColorVariant(ColorName.AstralTeal, ColorAdjustment.Tint, 8);
var deep = new ColorVariant(ColorName.AstralTeal, ColorAdjustment.Shade, 4);

// Opacity is the fourth component, and applies with or without an adjustment.
ColorVariant scrim = new ColorVariant(ColorName.IronFog, ColorAdjustment.Shade, 10).WithOpacity(160);
```

`ColorVariant` is a `readonly record struct`, so it compares and copies by value:

```csharp
var selected = teal with { Adjustment = ColorAdjustment.Tint, Factor = 5, Opacity = 48 };
```

## The palette

Thirty names in nine families, numbered so a family can grow without renumbering the rest.

| Family | Names |
|---|---|
| Neutral | `IronFog` `SilverNight` `BronzeDusk` |
| Red / Pink | `StellarRed` `NebulaRose` `LunarPink` |
| Orange / Yellow | `SolarAmber` `NebulaGold` `LunarYellow` |
| Olive / Lime | `EclipseOlive` `NebulaLime` `LunarSage` |
| Green | `AuroraGreen` `NebulaMint` `LunarFern` |
| Teal / Cyan | `AstralTeal` `NebulaCyan` `LunarMoss` |
| Blue | `QuantumBlue` `NebulaAqua` `LunarAzure` |
| Purple | `NovaPurple` `NebulaViolet` `LunarLavender` |
| Accent | `Comet` `Flare` `Ember` `Photon` `Vortex` `Halo` |

Each name carries a `[Description]` with its display form (`AstralTeal` → "Astral Teal").

To see them all, run the demo:

```
dotnet run --project examples/DemoApp.Colors
```

## Adjustments

`Factor` runs from `0` to `10`. At `0` an adjustment does nothing; at `10` a tint reaches white and a shade
reaches black. Anything outside that range throws `ArgumentOutOfRangeException`, as does an unknown
`ColorName`.

| | |
|---|---|
| `ColorAdjustment.None` | the base colour |
| `ColorAdjustment.Tint` | `channel + (255 - channel) * factor / 10` |
| `ColorAdjustment.Shade` | `channel * (1 - factor / 10)` |

`Opacity` is applied independently of the adjustment, so `WithOpacity` works on an unadjusted colour too.

## Contributing

This repository is a **read-only mirror**. Development happens in a private repository and everything here is
generated from it, so pull requests are switched off here — anything merged would be erased by the next
release.

Issues are open and welcome — bugs, questions and feature requests all belong here.

## License

MIT. See [LICENSE](LICENSE).
