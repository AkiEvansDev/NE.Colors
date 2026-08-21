using System.Drawing;
using NE.Colors;

// Paints the whole palette, and one name across the full tint/shade range, as truecolor ANSI blocks.
foreach (ColorName name in Enum.GetValues<ColorName>())
{
    ColorVariant variant = new(name);
    Console.WriteLine($"{Swatch(variant)}  {variant.ToHex()}  {name}");
}

Console.WriteLine();
Console.WriteLine($"{nameof(ColorName.AstralTeal)}, shade 10 -> tint 10:");

for (var factor = ColorVariant.MaxFactor; factor > 0; factor--)
{
    Console.Write(Swatch(new ColorVariant(ColorName.AstralTeal, ColorAdjustment.Shade, factor)));
}

Console.Write(Swatch(new ColorVariant(ColorName.AstralTeal)));

for (var factor = 1; factor <= ColorVariant.MaxFactor; factor++)
{
    Console.Write(Swatch(new ColorVariant(ColorName.AstralTeal, ColorAdjustment.Tint, factor)));
}

Console.WriteLine();

static string Swatch(ColorVariant variant)
{
    Color color = variant.ToColor();
    return $"\u001b[48;2;{color.R};{color.G};{color.B}m   \u001b[0m";
}
